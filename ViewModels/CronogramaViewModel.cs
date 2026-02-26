using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EventMaster.Models;
using EventMaster.Services;
using Microsoft.Extensions.Logging;
using System.Collections.ObjectModel;

namespace EventMaster.ViewModels
{
    [QueryProperty(nameof(EventoId), "EventoId")]
    public partial class CronogramaViewModel : BaseViewModel
    {
        private readonly LocalDbService _dbService;

        [ObservableProperty]
        private int _eventoId;

        public ObservableCollection<ActividadCronograma> Actividades { get; } = new();

        public CronogramaViewModel(LocalDbService dbService)
        {
            _dbService = dbService;
        }

        partial void OnEventoIdChanged(int value)
        {
            CargarCronogramaAsync(value);
        }

        public void RecargarDatos()
        {
            if (EventoId > 0)
            {
                CargarCronogramaAsync(EventoId);
            }
        }

        private async void CargarCronogramaAsync(int id)
        {
            IsBusy = true;
            var dbActividades = await _dbService.ObtenerCronogramaPorEventoAsync(id);

            Actividades.Clear();
            foreach (var act in dbActividades)
            {
                Actividades.Add(act);
            }
            IsBusy = false;
        }

        [RelayCommand]
        private async Task IrANuevaActividadAsync()
        {
            await Shell.Current.GoToAsync($"{nameof(Views.NuevaActividadPage)}?EventoId={this.EventoId}");
        }

        [RelayCommand]
        private async Task AlternarEstadoAsync(ActividadCronograma actividad)
        {
            if (actividad == null) return;

            // Cambiamos el estado (Pendiente <-> Completada)
            actividad.Completada = !actividad.Completada;

            await _dbService.GuardarActividadAsync(actividad);

            // Refrescamos la UI
            int index = Actividades.IndexOf(actividad);
            if (index >= 0)
            {
                Actividades[index] = actividad;
            }
        }

        [RelayCommand]
        private async Task VolverAsync()
        {
            await Shell.Current.GoToAsync("..");
        }

        [RelayCommand]
        private async Task EliminarActividadAsync(ActividadCronograma actividad)
        {
            if (actividad == null) return;

            bool confirmar = await Shell.Current.DisplayAlert("Eliminar Actividad", $"¿Borrar '{actividad.TituloActividad}' del cronograma?", "Sí", "Cancelar");

            if (confirmar)
            {
                await _dbService.EliminarActividadAsync(actividad);
                Actividades.Remove(actividad);
            }
        }
    }
}
