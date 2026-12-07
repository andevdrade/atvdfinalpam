using MauiApp1.Views;


namespace MauiApp1;
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(HomePage), typeof(HomePage));
            Routing.RegisterRoute(nameof(ConcluidasPage), typeof(ConcluidasPage));
            Routing.RegisterRoute(nameof(PendentesPage), typeof(PendentesPage));    
    }
    }

