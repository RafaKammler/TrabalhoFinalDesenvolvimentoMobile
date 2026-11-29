namespace ProjetoIntegradorMenuz.Views;

/// <summary>Comprovante do pagamento, exibido como página modal (PushModalAsync).</summary>
public partial class PaymentDonePage : ContentPage
{
    public PaymentDonePage(decimal totalPaid, int tableNumber)
    {
        InitializeComponent();
        AmountLabel.Text = totalPaid.ToString("C2");
        TableLabel.Text = tableNumber.ToString();
    }

    private async void VoltarMenu_Clicked(object sender, EventArgs e) => await CloseAsync();

    // Voltar (Android) no modal equivale a "Concluir".
    protected override bool OnBackButtonPressed()
    {
        _ = CloseAsync();
        return true;
    }

    private async Task CloseAsync()
    {
        await Navigation.PopModalAsync();
        await Shell.Current.Navigation.PopToRootAsync(false);
    }
}
