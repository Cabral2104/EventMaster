using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EventMaster.Models;
using EventMaster.Services;

namespace EventMaster.ViewModels
{
    [QueryProperty(nameof(EventoId), "EventoId")]
    public partial class DetalleEventoViewModel :BaseViewModel
    {
        private readonly LocalDbService _dbService;

        [ObservableProperty]
        private int _eventoId;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(TieneEvento))]
        [NotifyPropertyChangedFor(nameof(CostoSimulado))] // Notifica al simulador cuando carga el evento
        private Evento _eventoActual;

        public bool TieneEvento => EventoActual != null;

        // SIMULADOR DE PRESUPUESTOS
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CostoSimulado))]
        private int _invitadosSimulados = 50;

        public decimal CostoSimulado => TieneEvento ? EventoActual.CostoEstimadoPorPersona * InvitadosSimulados : 0;

        public DetalleEventoViewModel(LocalDbService dbService)
        {
            _dbService = dbService;
        }

        partial void OnEventoIdChanged(int value)
        {
            CargarDetallesAsync(value);
        }

        private async void CargarDetallesAsync(int id)
        {
            IsBusy = true;
            EventoActual = await _dbService.ObtenerEventoPorIdAsync(id);
            Title = EventoActual?.Nombre ?? "Dashboard";

            // Ajustamos el slider si el presupuesto total original da una pista de los invitados
            if (EventoActual != null && EventoActual.CostoEstimadoPorPersona > 0)
            {
                InvitadosSimulados = (int)(EventoActual.PresupuestoTotal / EventoActual.CostoEstimadoPorPersona);
            }

            IsBusy = false;
        }

        [RelayCommand]
        private async Task VolverAsync()
        {
            await Shell.Current.GoToAsync("..");
        }

        [RelayCommand]
        private async Task IrAInvitadosAsync()
        {
            if (EventoActual == null) return;
            await Shell.Current.GoToAsync($"{nameof(Views.InvitadosPage)}?EventoId={EventoActual.Id}");
        }

        [RelayCommand]
        private async Task IrACronogramaAsync()
        {
            if (EventoActual == null) return;
            await Shell.Current.GoToAsync($"{nameof(Views.CronogramaPage)}?EventoId={EventoActual.Id}");
        }
    }
}
