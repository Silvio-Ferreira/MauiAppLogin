using Microsoft.Extensions.DependencyInjection;

namespace MauiAppLogin
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = new Window(new AppShell());
            window.Height = 600;
            window.Width = 400;
            return window;

        }
    } //Fecha a classe App
} //Fecha o namespace MauiAppLogin