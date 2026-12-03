using Proyecto.MAUI.Pages;

namespace Proyecto.MAUI;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();
		Routing.RegisterRoute("detalle", typeof(DetalleCancionPage));
	}
}
