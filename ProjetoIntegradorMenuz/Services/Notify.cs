using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;

namespace ProjetoIntegradorMenuz.Services
{
    /// <summary>
    /// Mensagens rápidas (Toast do CommunityToolkit.Maui) para confirmar ações sem interromper o usuário:
    /// item adicionado ao pedido, produto salvo, usuário excluído etc.
    /// </summary>
    public static class Notify
    {
        public static async Task ToastAsync(string message, bool longDuration = false)
        {
            try
            {
                var duration = longDuration ? ToastDuration.Long : ToastDuration.Short;
                await MainThread.InvokeOnMainThreadAsync(() => Toast.Make(message, duration, 15).Show());
            }
            catch (Exception ex)
            {
                // Toast é só um aviso: se a plataforma não suportar, a ação já foi concluída mesmo assim.
                System.Diagnostics.Debug.WriteLine($"Toast indisponível: {ex.Message}");
            }
        }
    }
}
