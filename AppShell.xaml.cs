using EventMaster.Views;

namespace EventMaster
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(NuevoEventoPage), typeof(NuevoEventoPage));
            Routing.RegisterRoute(nameof(DetalleEventoPage), typeof(DetalleEventoPage));
            Routing.RegisterRoute(nameof(InvitadosPage), typeof(InvitadosPage));
            Routing.RegisterRoute(nameof(CronogramaPage), typeof(CronogramaPage));
            Routing.RegisterRoute(nameof(NuevaActividadPage), typeof(NuevaActividadPage));
        }
    }
}
