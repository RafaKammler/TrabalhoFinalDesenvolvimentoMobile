using ProjetoIntegradorMenuz.Views;

namespace ProjetoIntegradorMenuz.Services
{
    /// <summary>
    /// Troca a página raiz da janela entre as duas áreas do app:
    /// - <see cref="MainFlyoutPage"/>: tela inicial com menu lateral (FlyoutPage + NavigationPage);
    /// - <see cref="AppShell"/>: cardápio do cliente e telas da equipe (navegação Shell).
    /// As páginas são resolvidas sob demanda pelo IServiceProvider para não criar dependência circular
    /// (AppShell → MenuPage → MenuViewModel → AppNavigator).
    /// </summary>
    public class AppNavigator
    {
        private readonly IServiceProvider _services;

        public AppNavigator(IServiceProvider services) => _services = services;

        private static Window? Window => Application.Current?.Windows.FirstOrDefault();
        private MainFlyoutPage Home => _services.GetRequiredService<MainFlyoutPage>();
        private AppShell Shell => _services.GetRequiredService<AppShell>();

        /// <summary>Volta para a tela inicial (raiz da NavigationPage dentro do Flyout).</summary>
        public async Task ShowHomeAsync()
        {
            var home = Home;
            home.IsPresented = false;

            if (Window is { } window && window.Page != home)
                window.Page = home;

            if (home.Detail.Navigation.NavigationStack.Count > 1)
                await home.Detail.Navigation.PopToRootAsync();
        }

        /// <summary>Abre o cardápio do cliente.</summary>
        public async Task ShowCustomerMenuAsync()
        {
            var shell = await ShowShellAsync();
            await shell.GoToAsync("//MenuPage");
        }

        /// <summary>Abre o login da equipe por cima do cardápio (voltar leva ao cardápio).</summary>
        public async Task ShowStaffLoginAsync()
        {
            var shell = await ShowShellAsync();
            await shell.GoToAsync("//MenuPage");
            await shell.GoToAsync(nameof(LoginPage));
        }

        /// <summary>Empilha uma página na NavigationPage da tela inicial (PushAsync).</summary>
        public async Task PushOnHomeAsync(Page page)
        {
            var home = Home;
            home.IsPresented = false;
            await home.Detail.Navigation.PushAsync(page);
        }

        private async Task<AppShell> ShowShellAsync()
        {
            var shell = Shell;
            if (Window is not { } window || window.Page == shell)
                return shell;

            Home.IsPresented = false;
            var loaded = WaitLoadedAsync(shell);
            window.Page = shell;
            await loaded; // o Shell precisa estar na tela antes de aceitar GoToAsync
            return shell;
        }

        private static Task WaitLoadedAsync(VisualElement element)
        {
            if (element.IsLoaded) return Task.CompletedTask;

            var tcs = new TaskCompletionSource();
            void OnLoaded(object? sender, EventArgs e)
            {
                element.Loaded -= OnLoaded;
                tcs.TrySetResult();
            }
            element.Loaded += OnLoaded;

            // Segurança: não trava a navegação se o evento não vier.
            return Task.WhenAny(tcs.Task, Task.Delay(1500));
        }
    }
}
