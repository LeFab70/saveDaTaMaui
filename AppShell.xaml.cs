namespace SaveDataApp;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();

		Routing.RegisterRoute(nameof(Pages.UserEditPage), typeof(Pages.UserEditPage));
	}
}
