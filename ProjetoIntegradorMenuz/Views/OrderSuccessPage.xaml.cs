namespace ProjetoIntegradorMenuz.Views;

/// <summary>Confirmação do pedido, exibida como página modal (PushModalAsync) por cima do carrinho.</summary>
public partial class OrderSuccessPage : ContentPage
{
    public OrderSuccessPage()
    {
        InitializeComponent();
    }

    private async void Acompanhar_Clicked(object sender, EventArgs e) => await CloseAsync(openMyOrders: true);

    private async void VoltarMenu_Clicked(object sender, EventArgs e) => await CloseAsync(openMyOrders: false);

    // Voltar (Android) no modal equivale a "Voltar ao cardápio".
    protected override bool OnBackButtonPressed()
    {
        _ = CloseAsync(openMyOrders: false);
        return true;
    }

    /// <summary>Fecha o modal, tira o carrinho da pilha e, se pedido, abre "Meus pedidos" por cima do cardápio.</summary>
    private async Task CloseAsync(bool openMyOrders)
    {
        await Navigation.PopModalAsync();
        await Shell.Current.Navigation.PopToRootAsync(false);
        if (openMyOrders)
            await Shell.Current.GoToAsync(nameof(MyOrdersPage));
    }
}
