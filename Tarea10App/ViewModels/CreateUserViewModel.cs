using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Tarea10App.Models;
using Tarea10App.Services;

namespace Tarea10App.ViewModels;

public partial class CreateUserViewModel : BaseViewModel
{
    private readonly IUserApiService _apiService;
    private readonly INotificationService _notificationService;

    public CreateUserViewModel(
        IUserApiService apiService,
        IConnectivityService connectivityService,
        INotificationService notificationService)
        : base(connectivityService)
    {
        _apiService = apiService;
        _notificationService = notificationService;
        Title = "Nuevo Usuario";
    }

    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private string _username = string.Empty;

    [ObservableProperty]
    private string _email = string.Empty;

    [ObservableProperty]
    private string _phone = string.Empty;

    [ObservableProperty]
    private string _website = string.Empty;

    [ObservableProperty]
    private bool _hasCreatedResult;

    [ObservableProperty]
    private int _createdUserId;

    [ObservableProperty]
    private string _createdSummary = string.Empty;

    [RelayCommand]
    private async Task CreateUserAsync()
    {
        if (IsBusy)
            return;

        if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Email))
        {
            SetError("Ingresa al menos el nombre y el correo electrónico.", CreateUserAsync);
            return;
        }

        try
        {
            IsBusy = true;
            ClearError();
            HasCreatedResult = false;

            var request = new CreateUserRequest
            {
                Name = Name.Trim(),
                Username = string.IsNullOrWhiteSpace(Username) ? Name.Trim().ToLowerInvariant().Replace(" ", ".") : Username.Trim(),
                Email = Email.Trim(),
                Phone = Phone.Trim(),
                Website = Website.Trim()
            };

            var result = await _apiService.CreateUserAsync(request);
            if (!result.IsSuccess || result.Data is null)
            {
                string msg = result.ErrorMessage ?? "No se pudo crear el usuario.";
                SetError(msg, CreateUserAsync);
                if (result.IsNoInternet)
                {
                    await _notificationService.ShowWarningAsync("Sin conexión a internet. Petición cancelada.");
                }
                return;
            }

            CreatedUserId = result.Data.Id;
            CreatedSummary = $"Usuario creado con ID: {result.Data.Id}\nNombre: {result.Data.Name}\nCorreo: {result.Data.Email}";
            HasCreatedResult = true;

            WeakReferenceMessenger.Default.Send(new UserCreatedMessage(result.Data));
            await _notificationService.ShowSuccessAsync($"Usuario creado correctamente (ID: {result.Data.Id})");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private static async Task GoBackAsync()
    {
        await Shell.Current.GoToAsync("..");
    }
}

