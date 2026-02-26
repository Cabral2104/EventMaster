using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EventMaster.Models;
using EventMaster.Services;
using EventMaster.Views;

namespace EventMaster.ViewModels
{
    public partial class EventosViewModel : BaseViewModel
    {
        private readonly LocalDbService _dbService;

        public ObservableCollection<Evento> Eventos { get; } = new();

        public EventosViewModel(LocalDbService dbService)
        {
            _dbService = dbService;
            Title = "Mis Eventos";
        }

        [RelayCommand]
        private async Task CargarEventosAsync()
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;
                var eventosDb = await _dbService.ObtenerEventosActivosAsync();

                Eventos.Clear();
                foreach (var evento in eventosDb)
                {
                    Eventos.Add(evento);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al cargar eventos: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task IrANuevoEventoAsync()
        {
            await Shell.Current.GoToAsync(nameof(NuevoEventoPage));
        }

        [RelayCommand]
        private async Task SeleccionarEventoAsync(Evento eventoSeleccionado)
        {
            if (eventoSeleccionado == null) return;

            // Navegamos pasando el ID del evento como parámetro
            await Shell.Current.GoToAsync($"{nameof(DetalleEventoPage)}?EventoId={eventoSeleccionado.Id}");
        }

        [RelayCommand]
        private async Task EliminarEventoAsync(Evento evento)
        {
            if (evento == null) return;

            bool confirmar = await Shell.Current.DisplayAlert("Eliminar Evento", $"¿Seguro que deseas eliminar '{evento.Nombre}'? Esta acción no se puede deshacer.", "Sí, eliminar", "Cancelar");

            if (confirmar)
            {
                await _dbService.EliminarEventoAsync(evento);
                Eventos.Remove(evento); // Lo quita de la lista visual al instante
            }
        }
    }
}
