using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EventMaster.Models;
using EventMaster.Services;
using Microsoft.Extensions.Logging;
using System.Collections.ObjectModel;

namespace EventMaster.ViewModels
{
    [QueryProperty(nameof(EventoId), "EventoId")]
    public partial class InvitadosViewModel : BaseViewModel
    {
        private readonly LocalDbService _dbService;

        [ObservableProperty]
        private int _eventoId;

        public ObservableCollection<Invitado> Invitados { get; } = new();

        [ObservableProperty]
        private int _totalInvitados;

        [ObservableProperty]
        private int _totalAsistentes;

        public InvitadosViewModel(LocalDbService dbService)
        {
            _dbService = dbService;
        }

        partial void OnEventoIdChanged(int value)
        {
            CargarInvitadosAsync(value);
        }

        private async void CargarInvitadosAsync(int id)
        {
            IsBusy = true;
            var invitadosDb = await _dbService.ObtenerInvitadosPorEventoAsync(id);

            Invitados.Clear();
            foreach (var inv in invitadosDb)
            {
                Invitados.Add(inv);
            }

            ActualizarContadores();
            IsBusy = false;
        }

        private void ActualizarContadores()
        {
            TotalInvitados = Invitados.Count;
            TotalAsistentes = Invitados.Count(i => i.Asistio);
        }

        [RelayCommand]
        private async Task AgregarInvitadoRápidoAsync()
        {
            // Ventana nativa para agregar un nombre rápidamente sin salir de la pantalla
            string nombre = await Shell.Current.DisplayPromptAsync("Nuevo Invitado", "Ingresa el nombre completo del invitado:", "Guardar", "Cancelar");

            if (!string.IsNullOrWhiteSpace(nombre))
            {
                var nuevoInvitado = new Invitado
                {
                    EventoId = this.EventoId,
                    NombreCompleto = nombre,
                    Asistio = false
                };

                await _dbService.GuardarInvitadoAsync(nuevoInvitado);
                Invitados.Add(nuevoInvitado);
                ActualizarContadores();
            }
        }

        [RelayCommand]
        private async Task HacerCheckInAsync(Invitado invitado)
        {
            if (invitado == null) return;

            // Invertimos el estado de asistencia
            invitado.Asistio = !invitado.Asistio;

            // Guardamos el cambio en SQLite inmediatamente
            await _dbService.GuardarInvitadoAsync(invitado);

            int index = Invitados.IndexOf(invitado);
            if (index >= 0)
            {
                Invitados[index] = invitado;
            }

            ActualizarContadores();
        }

        [RelayCommand]
        private async Task VolverAsync()
        {
            await Shell.Current.GoToAsync("..");
        }

        [RelayCommand]
        private async Task EliminarInvitadoAsync(Invitado invitado)
        {
            if (invitado == null) return;

            bool confirmar = await Shell.Current.DisplayAlert("Eliminar Invitado", $"¿Quitar a {invitado.NombreCompleto} de la lista?", "Sí", "Cancelar");

            if (confirmar)
            {
                await _dbService.EliminarInvitadoAsync(invitado);
                Invitados.Remove(invitado);
                ActualizarContadores(); // Actualiza los números del Dashboard superior
            }
        }
    }
}
