using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Tarea10App.Models;
using Tarea10App.Services;

namespace Tarea10App.ViewModels;

public partial class UserDetailViewModel : BaseViewModel, IQueryAttributable
{
    private readonly IUserApiService _apiService;
    private readonly INotificationService _notificationService;
    private int _userId;

    public UserDetailViewModel(
        IUserApiService apiService,
        IConnectivityService connectivityService,
        INotificationService notificationService)
        : base(connectivityService)
    {
        _apiService = apiService;
        _notificationService = notificationService;
        Title = "Detalle de Usuario";
    }

    [ObservableProperty]
    private User? _user;

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("userId", out var rawId) &&
            int.TryParse(rawId?.ToString(), out int id))
        {
            _userId = id;
            _ = LoadUserAsync();
        }
    }

    [RelayCommand]
    private async Task LoadUserAsync()
    {
        if (IsBusy || _userId <= 0)
            return;

        try
        {
            IsBusy = true;
            ClearError();

            var result = await _apiService.GetUserByIdAsync(_userId);
            if (!result.IsSuccess || result.Data is null)
            {
                string msg = result.ErrorMessage ?? "No se pudo cargar el detalle del usuario.";
                SetError(msg, LoadUserAsync);
                if (result.IsNoInternet)
                {
                    await _notificationService.ShowWarningAsync("Sin conexión a internet. Petición cancelada.");
                }
                return;
            }

            User = result.Data;
            Title = User.Name;
            await _notificationService.ShowSuccessAsync($"Usuario #{User.Id} cargado");
        }
        finally
        {
            IsBusy = false;
        }
    }
}

