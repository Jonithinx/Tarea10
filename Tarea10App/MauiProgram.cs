using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using Tarea10App.Services;
using Tarea10App.ViewModels;
using Tarea10App.Views;

namespace Tarea10App;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services.AddSingleton<IConnectivityService, ConnectivityService>();
        builder.Services.AddSingleton<INotificationService, NotificationService>();
        builder.Services.AddSingleton(new HttpClient
        {
            BaseAddress = new Uri("https://jsonplaceholder.typicode.com/"),
            Timeout = TimeSpan.FromSeconds(10)
        });
        builder.Services.AddSingleton<IUserApiService, UserApiService>();

        builder.Services.AddSingleton<UsersViewModel>();
        builder.Services.AddTransient<UserDetailViewModel>();
        builder.Services.AddTransient<CreateUserViewModel>();

        builder.Services.AddSingleton<UsersPage>();
        builder.Services.AddTransient<UserDetailPage>();
        builder.Services.AddTransient<CreateUserPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
