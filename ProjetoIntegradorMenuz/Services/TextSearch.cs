using System.Globalization;

namespace ProjetoIntegradorMenuz.Services
{
    /// <summary>Busca de texto usada nos filtros em tempo real: ignora maiúsculas e acentos ("pao" encontra "Pão").</summary>
    public static class TextSearch
    {
        private static readonly CompareInfo Compare = CultureInfo.GetCultureInfo("pt-BR").CompareInfo;
        private const CompareOptions Options = CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace;

        /// <summary>True se a busca estiver vazia ou aparecer em algum dos campos.</summary>
        public static bool Matches(string? query, params string?[] fields)
        {
            if (string.IsNullOrWhiteSpace(query)) return true;
            var q = query.Trim();
            return fields.Any(f => !string.IsNullOrEmpty(f) && Compare.IndexOf(f, q, Options) >= 0);
        }
    }
}
