using EventMaster.ViewModels;

namespace EventMaster.Views;

public partial class NuevoEventoPage : ContentPage
{
	public NuevoEventoPage(NuevoEventoViewModel viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
    }
}