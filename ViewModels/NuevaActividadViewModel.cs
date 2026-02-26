using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EventMaster.Models;
using EventMaster.Services;
using Microsoft.Extensions.Logging;

namespace EventMaster.ViewModels
{
    [QueryProperty(nameof(EventoId), "EventoId")]
    public partial class NuevaActividadViewModel : BaseViewModel
    {
        private readonly LocalDbService _dbService;

        [ObservableProperty]
        private int _eventoId;

        [ObservableProperty]
        private string _tituloActividad = string.Empty;

        [ObservableProperty]
        private TimeSpan _horaInicio = new TimeSpan(12, 0, 0); // 12:00 PM por defecto

        [ObservableProperty]
        private TimeSpan _horaFin = new TimeSpan(13, 0, 0); // 1:00 PM por defecto

        [ObservableProperty]
        private string _notasLogistica = string.Empty;

        public NuevaActividadViewModel(LocalDbService dbService)
        {
            _dbService = dbService;
        }

        [RelayCommand]
        private async Task GuardarActividadAsync()
        {
            if (string.IsNullOrWhiteSpace(TituloActividad))
            {
                await Shell.Current.DisplayAlert("Validación", "El título de la actividad es obligatorio.", "OK");
                return;
            }

            IsBusy = true;

            var nuevaActividad = new ActividadCronograma
            {
                EventoId = this.EventoId,
                TituloActividad = this.TituloActividad,
                HoraInicio = this.HoraInicio,
                HoraFin = this.HoraFin,
                NotasLogistica = this.NotasLogistica,
                Completada = false
            };

            await _dbService.GuardarActividadAsync(nuevaActividad);

            IsBusy = false;

            // Regresamos al cronograma
            await Shell.Current.GoToAsync("..");
        }

        [RelayCommand]
        private async Task CancelarAsync()
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
