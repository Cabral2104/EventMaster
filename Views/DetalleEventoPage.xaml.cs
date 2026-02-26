using EventMaster.ViewModels;

namespace EventMaster.Views;

public partial class DetalleEventoPage : ContentPage
{
	public DetalleEventoPage(DetalleEventoViewModel viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
    }
}