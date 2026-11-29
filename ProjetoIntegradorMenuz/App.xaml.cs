using System.Globalization;
using ProjetoIntegradorMenuz.Services;

namespace ProjetoIntegradorMenuz
{
    public partial class App : Application
    {
        private readonly ThemeService _theme;
        private readonly IServiceProvider _services;

        public App(ThemeService theme, IServiceProvider services)
        {
            // Garante "R$ 24,90" nos StringFormat dos bindings, independente do idioma do dispositivo.
            var ptBr = new CultureInfo("pt-BR");
            CultureInfo.DefaultThreadCurrentCulture = ptBr;
            CultureInfo.DefaultThreadCurrentUICulture = ptBr;
            CultureInfo.CurrentCulture = ptBr;

            InitializeComponent();

            // Aparência salva no aparelho já na primeira tela; a do servidor chega logo depois.
            _theme = theme;
            _services = services;
            _theme.ApplyCached();
        }

        // A janela abre na tela inicial (FlyoutPage); o cardápio (Shell) entra pelo AppNavigator.
        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = new Window(_services.GetRequiredService<Views.MainFlyoutPage>()) { Title = _theme.RestaurantName };
            _ = _theme.RefreshFromServerAsync();
            return window;
        }
    }
}
