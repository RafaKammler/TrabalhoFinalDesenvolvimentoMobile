namespace ProjetoIntegradorMenuz.Models
{
    /// <summary>Destinos que a tela inicial e o menu lateral (Flyout) oferecem.</summary>
    public enum HomeDestination
    {
        Home,          // tela inicial
        CustomerMenu,  // cardápio do cliente (Shell)
        Staff,         // login da equipe (cozinha/gerência)
        About          // sobre o app (TabbedPage)
    }

    /// <summary>Item do menu lateral e dos atalhos da tela inicial.</summary>
    public class HomeMenuItem
    {
        public HomeMenuItem(string title, string icon, string description, HomeDestination destination)
        {
            Title = title;
            Icon = icon;
            Description = description;
            Destination = destination;
        }

        public string Title { get; }
        public string Icon { get; }
        public string Description { get; }
        public HomeDestination Destination { get; }
    }
}
