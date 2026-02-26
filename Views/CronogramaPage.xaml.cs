using EventMaster.ViewModels;
namespace EventMaster.Views;

public partial class CronogramaPage : ContentPage
{
	public CronogramaPage(CronogramaViewModel viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is CronogramaViewModel vm)
        {
            vm.RecargarDatos();
        }
    }
}