using EventMaster.ViewModels;

namespace EventMaster.Views;

public partial class NuevaActividadPage : ContentPage
{
	public NuevaActividadPage(NuevaActividadViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
    }
}