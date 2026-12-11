namespace Tarea10App.Services;

public interface IConnectivityService
{
    bool IsConnected { get; }
    event EventHandler<bool>? ConnectivityChanged;
}

public sealed class ConnectivityService : IConnectivityService, IDisposable
{
    private bool _disposed;

    public ConnectivityService()
    {
        Connectivity.Current.ConnectivityChanged += OnPlatformConnectivityChanged;
    }

    public bool IsConnected => Connectivity.Current.NetworkAccess == NetworkAccess.Internet;

    public event EventHandler<bool>? ConnectivityChanged;

    private void OnPlatformConnectivityChanged(object? sender, ConnectivityChangedEventArgs e)
    {
        bool hasInternet = e.NetworkAccess == NetworkAccess.Internet;
        MainThread.BeginInvokeOnMainThread(() =>
        {
            ConnectivityChanged?.Invoke(this, hasInternet);
        });
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        Connectivity.Current.ConnectivityChanged -= OnPlatformConnectivityChanged;
        _disposed = true;
    }
}

