using Microsoft.Extensions.Logging;
using Proyecto.MAUI.Services;

namespace Proyecto.MAUI;

public static class MauiProgram
{
	public static AuthSession Sesion { get; set; } = new();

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

#if DEBUG
		builder.Logging.AddDebug();
#endif

		builder.Services.AddSingleton(Sesion);
		builder.Services.AddSingleton<ApiClient>();
		builder.Services.AddSingleton<McpChatService>();

		return builder.Build();
	}
}
