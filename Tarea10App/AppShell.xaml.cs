using Tarea10App.Views;

namespace Tarea10App;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(UserDetailPage), typeof(UserDetailPage));
        Routing.RegisterRoute(nameof(CreateUserPage), typeof(CreateUserPage));
    }
}
