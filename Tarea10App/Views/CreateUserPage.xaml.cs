using Tarea10App.ViewModels;

namespace Tarea10App.Views;

public partial class CreateUserPage : ContentPage
{
    private readonly CreateUserViewModel _viewModel;

    public CreateUserPage(CreateUserViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.SubscribeConnectivity();
    }

    protected override void OnDisappearing()
    {
        _viewModel.UnsubscribeConnectivity();
        base.OnDisappearing();
    }
}

