using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Tarea10App.Models;
using Tarea10App.Services;
using Tarea10App.Views;

namespace Tarea10App.ViewModels;

public sealed record UserCreatedMessage(User CreatedUser);

public partial class UsersViewModel : BaseViewModel
{
    private readonly IUserApiService _apiService;
    private readonly INotificationService _notificationService;
    private readonly List<User> _allUsers = [];
    private bool _hasLoadedInitially;

    public UsersViewModel(
        IUserApiService apiService,
        IConnectivityService connectivityService,
        INotificationService notificationService)
        : base(connectivityService)
    {
        _apiService = apiService;
        _notificationService = notificationService;
        Title = "Gestor Usuarios";

        WeakReferenceMessenger.Default.Register<UserCreatedMessage>(this, (_, message) =>
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                _allUsers.Insert(0, message.CreatedUser);
                ApplyFilter();
            });
        });
    }

    public ObservableCollection<User> Users { get; } = [];

    [ObservableProperty]
    private bool _isRefreshing;

    [ObservableProperty]
    private string _searchQuery = string.Empty;

    partial void OnSearchQueryChanged(string value)
    {
        ApplyFilter();
    }

    public async Task InitializeAsync()
    {
        if (_hasLoadedInitially)
            return;

        _hasLoadedInitially = true;
        await LoadUsersAsync();
    }

    [RelayCommand]
    private async Task LoadUsersAsync()
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;
            ClearError();

            var result = await _apiService.GetUsersAsync();
            if (!result.IsSuccess || result.Data is null)
            {
                string msg = result.ErrorMessage ?? "No se pudieron cargar los usuarios.";
                SetError(msg, LoadUsersAsync);
                if (result.IsNoInternet)
                {
                    await _notificationService.ShowWarningAsync("Sin conexión a internet. Petición cancelada.");
                }
                return;
            }

            _allUsers.Clear();
            _allUsers.AddRange(result.Data);
            ApplyFilter();

            await _notificationService.ShowSuccessAsync("Lista de usuarios actualizada");
        }
        finally
        {
            IsBusy = false;
            IsRefreshing = false;
        }
    }

    [RelayCommand]
    private async Task RefreshUsersAsync()
    {
        IsRefreshing = true;
        await LoadUsersAsync();
    }

    [RelayCommand]
    private async Task GoToDetailAsync(User? user)
    {
        if (user is null)
            return;

        await Shell.Current.GoToAsync($"{nameof(UserDetailPage)}?userId={user.Id}");
    }

    [RelayCommand]
    private async Task GoToCreateUserAsync()
    {
        await Shell.Current.GoToAsync(nameof(CreateUserPage));
    }

    private void ApplyFilter()
    {
        Users.Clear();

        IEnumerable<User> filtered = _allUsers;
        if (!string.IsNullOrWhiteSpace(SearchQuery))
        {
            string query = SearchQuery.Trim();
            filtered = _allUsers.Where(u =>
                u.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                u.Username.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                u.Email.Contains(query, StringComparison.OrdinalIgnoreCase));
        }

        foreach (var user in filtered)
        {
            Users.Add(user);
        }
    }
}

