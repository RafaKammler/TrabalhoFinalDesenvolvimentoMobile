using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProjetoIntegradorMenuz.Models;
using ProjetoIntegradorMenuz.Services;
using ProjetoIntegradorMenuz.Views;

namespace ProjetoIntegradorMenuz.ViewModels
{
    /// <summary>Tela inicial e menu lateral (Flyout): leva a cada área do app.</summary>
    public partial class HomeViewModel : ObservableObject
    {
        private readonly AppNavigator _navigator;

        public HomeViewModel(AppNavigator navigator, ThemeService theme, TableService table)
        {
            _navigator = navigator;
            Theme = theme;
            Table = table;

            MenuItems = new[]
            {
                new HomeMenuItem("Início", "grid", "Tela inicial do app", HomeDestination.Home),
                new HomeMenuItem("Cardápio", "utensils", "Ver produtos, montar o pedido e acompanhar a conta da mesa", HomeDestination.CustomerMenu),
                new HomeMenuItem("Área da equipe", "lock", "Login da cozinha e da gerência (pedidos, cardápio e usuários)", HomeDestination.Staff),
                new HomeMenuItem("Sobre o app", "book", "Funcionalidades, como usar e tecnologias", HomeDestination.About),
            };

            Shortcuts = MenuItems.Where(i => i.Destination != HomeDestination.Home).ToList();
        }

        /// <summary>Nome e inicial do estabelecimento (definidos pela gerência em "Aparência").</summary>
        public ThemeService Theme { get; }

        public TableService Table { get; }

        /// <summary>Itens do menu lateral (ListView do Flyout).</summary>
        public IReadOnlyList<HomeMenuItem> MenuItems { get; }

        /// <summary>Cartões de atalho da tela inicial.</summary>
        public IReadOnlyList<HomeMenuItem> Shortcuts { get; }

        [RelayCommand]
        private Task GoToAsync(HomeMenuItem? item) => item?.Destination switch
        {
            HomeDestination.Home => _navigator.ShowHomeAsync(),
            HomeDestination.CustomerMenu => _navigator.ShowCustomerMenuAsync(),
            HomeDestination.Staff => _navigator.ShowStaffLoginAsync(),
            HomeDestination.About => _navigator.PushOnHomeAsync(new AboutPage()),
            _ => Task.CompletedTask
        };

        [RelayCommand]
        private Task OpenMenuAsync() => _navigator.ShowCustomerMenuAsync();
    }
}
