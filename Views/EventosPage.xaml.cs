namespace EventMaster.Views;
using EventMaster.ViewModels;

public partial class EventosPage : ContentPage
{
    private readonly EventosViewModel _viewModel;
    public EventosPage(EventosViewModel viewModel)
	{
		InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }   
    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (_viewModel.CargarEventosCommand.CanExecute(null))
        {
            _viewModel.CargarEventosCommand.Execute(null);
        }
    }
}