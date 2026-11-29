using ProjetoIntegradorMenuz.ViewModels;

namespace ProjetoIntegradorMenuz.Views
{
    public partial class MainFlyoutPage : FlyoutPage
    {
        public MainFlyoutPage(HomeViewModel vm, HomePage home)
        {
            InitializeComponent();
            BindingContext = vm;

            // Detail = NavigationPage: a tela inicial é a raiz e "Sobre o app" é empilhada com PushAsync.
            var navigation = new NavigationPage(home);
            navigation.SetDynamicResource(NavigationPage.BarBackgroundColorProperty, "MzSurface");
            navigation.SetDynamicResource(NavigationPage.BarTextColorProperty, "MzText");
            Detail = navigation;
        }
    }
}
