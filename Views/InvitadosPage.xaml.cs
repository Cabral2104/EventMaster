using EventMaster.ViewModels;

namespace EventMaster.Views;

public partial class InvitadosPage : ContentPage
{
	public InvitadosPage(InvitadosViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}