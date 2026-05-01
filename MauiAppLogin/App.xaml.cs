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
            var window = new Window(new Login());
            window.Height = 600;
            window.Width = 400;

            VerificarLogin(window);
            return window;

        }

        private async void VerificarLogin(Window window)
        {
            try
            {
                string? usuario_logado = await SecureStorage.Default.GetAsync("usuario_logado");

                // Garantimos que a troca de página ocorra na Thread Principal (UI Thread)
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    if (usuario_logado == null)
                        window.Page = new Login();
                    else
                        window.Page = new Protegida();
                });
            }
            catch (Exception)
            {
                // Caso ocorra erro no SecureStorage
                window.Page = new Login();
            }
        } //Fecha o método VerificarLogin
} //Fecha a classe App
} //Fecha o namespace MauiAppLogin