using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;

namespace Tarea10App.Services;

public interface INotificationService
{
    Task ShowSuccessAsync(string message);
    Task ShowWarningAsync(string message);
}

public sealed class NotificationService : INotificationService
{
    public Task ShowSuccessAsync(string message)
    {
        return ShowSnackbarAsync(message, Color.FromArgb("#10B981"));
    }

    public Task ShowWarningAsync(string message)
    {
        return ShowSnackbarAsync(message, Color.FromArgb("#EA580C"));
    }

    private static Task ShowSnackbarAsync(string message, Color backgroundColor)
    {
        return MainThread.InvokeOnMainThreadAsync(async () =>
        {
            var options = new SnackbarOptions
            {
                BackgroundColor = backgroundColor,
                TextColor = Colors.White,
                ActionButtonTextColor = Colors.White,
                CornerRadius = new CornerRadius(10),
                Font = Microsoft.Maui.Font.SystemFontOfSize(14),
                ActionButtonFont = Microsoft.Maui.Font.SystemFontOfSize(14, FontWeight.Bold)
            };

            var snackbar = Snackbar.Make(
                message,
                action: null,
                actionButtonText: "OK",
                duration: TimeSpan.FromSeconds(4),
                visualOptions: options);

            await snackbar.Show();
        });
    }
}

