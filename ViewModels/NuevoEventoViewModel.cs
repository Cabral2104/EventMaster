using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EventMaster.Models;
using EventMaster.Services;

namespace EventMaster.ViewModels
{
    public partial class NuevoEventoViewModel : BaseViewModel
    {
        private readonly LocalDbService _dbService;

        [ObservableProperty]
        private string _nombre = string.Empty;

        [ObservableProperty]
        private string _lugar = string.Empty;

        [ObservableProperty]
        private DateTime _fechaEvento = DateTime.Now.AddDays(7); // Sugiere una semana a futuro por defecto

        [ObservableProperty]
        private decimal _presupuestoTotal;

        [ObservableProperty]
        private decimal _costoEstimadoPorPersona;

        public NuevoEventoViewModel(LocalDbService dbService)
        {
            _dbService = dbService;
            Title = "Crear Evento";
        }

        [RelayCommand]
        private async Task GuardarEventoAsync()
        {
            // Validación básica
            if (string.IsNullOrWhiteSpace(Nombre) || string.IsNullOrWhiteSpace(Lugar))
            {
                await Shell.Current.DisplayAlert("Validación", "El nombre y el lugar son obligatorios.", "OK");
                return;
            }

            if (IsBusy) return;

            try
            {
                IsBusy = true;

                var nuevoEvento = new Evento
                {
                    Nombre = this.Nombre,
                    Lugar = this.Lugar,
                    FechaEvento = this.FechaEvento,
                    PresupuestoTotal = this.PresupuestoTotal,
                    CostoEstimadoPorPersona = this.CostoEstimadoPorPersona
                };

                await _dbService.GuardarEventoAsync(nuevoEvento);

                // Regresa a la pantalla anterior después de guardar
                await Shell.Current.GoToAsync("..");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al guardar: {ex.Message}");
                await Shell.Current.DisplayAlert("Error", "Ocurrió un problema al guardar el evento.", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task CancelarAsync()
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
