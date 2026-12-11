using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Tarea10App.Services;

namespace Tarea10App.ViewModels;

public partial class BaseViewModel : ObservableObject
{
    private readonly IConnectivityService _connectivityService;
    private Func<Task>? _lastFailedAction;
    private bool _isSubscribed;

    protected BaseViewModel(IConnectivityService connectivityService)
    {
        _connectivityService = connectivityService;
        _isOffline = !connectivityService.IsConnected;
    }

    [ObservableProperty]
    private string _title = string.Empty;

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private bool _hasError;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    [ObservableProperty]
    private bool _isOffline;

    public void SubscribeConnectivity()
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            IsOffline = !_connectivityService.IsConnected;
        });

        if (_isSubscribed)
            return;

        _connectivityService.ConnectivityChanged += OnConnectivityChanged;
        _isSubscribed = true;
    }

    public void UnsubscribeConnectivity()
    {
        if (!_isSubscribed)
            return;

        _connectivityService.ConnectivityChanged -= OnConnectivityChanged;
        _isSubscribed = false;
    }

    private void OnConnectivityChanged(object? sender, bool isConnected)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            IsOffline = !isConnected;
        });
    }

    protected void SetError(string message, Func<Task> retryAction)
    {
        ErrorMessage = message;
        HasError = true;
        _lastFailedAction = retryAction;
    }

    protected void ClearError()
    {
        HasError = false;
        ErrorMessage = string.Empty;
        _lastFailedAction = null;
    }

    [RelayCommand]
    private async Task RetryAsync()
    {
        if (_lastFailedAction is null || IsBusy)
            return;

        await _lastFailedAction();
    }
}

