using Microsoft.Extensions.Logging;

namespace SaveDataApp;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

#if !WINDOWS
		SQLitePCL.Batteries_V2.Init();
#endif

		builder.Services.AddSingleton<Services.AppDatabase>();
		builder.Services.AddSingleton<Services.PasswordVault>();
		builder.Services.AddSingleton<Services.AppPreferences>();

		builder.Services.AddTransient<Pages.UsersPage>();
		builder.Services.AddTransient<Pages.UserEditPage>();
		builder.Services.AddTransient<Pages.SettingsPage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
