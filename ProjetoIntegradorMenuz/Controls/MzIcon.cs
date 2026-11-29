using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Maui.Controls.Shapes;
using Path = Microsoft.Maui.Controls.Shapes.Path;

namespace ProjetoIntegradorMenuz.Controls
{
    /// <summary>
    /// Ícone vetorial de traço. Ex.: &lt;controls:MzIcon Name="bag" Size="20" Color="{DynamicResource MzText}" /&gt;.
    /// As coordenadas do desenho (grade 24×24) são multiplicadas pelo tamanho pedido, sem engrossar o traço.
    /// Escalar o próprio desenho (e não usar RenderTransform) evita que o Windows recorte o ícone
    /// pelo tamanho do controle antes de reduzi-lo.
    /// </summary>
    public class MzIcon : ContentView
    {
        private static readonly PathGeometryConverter Converter = new();

        public static readonly new BindableProperty NameProperty = BindableProperty.Create(
            nameof(Name), typeof(string), typeof(MzIcon), null, propertyChanged: (b, _, _) => ((MzIcon)b).UpdateGeometry());

        public static readonly BindableProperty SizeProperty = BindableProperty.Create(
            nameof(Size), typeof(double), typeof(MzIcon), 20d, propertyChanged: (b, _, _) => ((MzIcon)b).UpdateSize());

        public static readonly BindableProperty ColorProperty = BindableProperty.Create(
            nameof(Color), typeof(Color), typeof(MzIcon), Colors.Black,
            propertyChanged: (b, _, n) => ((MzIcon)b)._path.Stroke = new SolidColorBrush((Color)n));

        private readonly Path _path = new()
        {
            Fill = null,
            Stroke = new SolidColorBrush(Colors.Black),
            StrokeThickness = 1.8,
            StrokeLineCap = PenLineCap.Round,
            StrokeLineJoin = PenLineJoin.Round,
            Aspect = Stretch.None,
            HorizontalOptions = LayoutOptions.Start,
            VerticalOptions = LayoutOptions.Start
        };

        public MzIcon()
        {
            Content = _path;
            HorizontalOptions = LayoutOptions.Center;
            VerticalOptions = LayoutOptions.Center;
            InputTransparent = true;
            UpdateSize();
        }

        /// <summary>Nome do ícone em <see cref="IconGeometry.Paths"/>.</summary>
        public new string? Name
        {
            get => (string?)GetValue(NameProperty);
            set => SetValue(NameProperty, value);
        }

        public double Size
        {
            get => (double)GetValue(SizeProperty);
            set => SetValue(SizeProperty, value);
        }

        public Color Color
        {
            get => (Color)GetValue(ColorProperty);
            set => SetValue(ColorProperty, value);
        }

        private void UpdateGeometry() =>
            // Cada ícone ganha a sua própria geometria (não compartilhar a mesma instância entre controles).
            _path.Data = Name is { } name && IconGeometry.Paths.TryGetValue(name, out var data)
                ? Converter.ConvertFromInvariantString(ScalePathData(data, Size / 24d)) as Geometry
                : null;

        private void UpdateSize()
        {
            WidthRequest = HeightRequest = Size;
            _path.WidthRequest = _path.HeightRequest = Size;
            UpdateGeometry();
        }

        private static readonly Regex Token = new(@"[A-Za-z]|-?(?:\d+\.?\d*|\.\d+)(?:[eE][-+]?\d+)?", RegexOptions.Compiled);

        /// <summary>
        /// Multiplica as coordenadas do "d" do SVG pela escala. Nos arcos (A/a) a rotação e as duas flags
        /// (posições 3, 4 e 5 de cada grupo de 7 números) não são coordenadas e ficam como estão.
        /// </summary>
        private static string ScalePathData(string data, double scale)
        {
            if (Math.Abs(scale - 1) < 0.0001) return data;

            var sb = new StringBuilder(data.Length + 16);
            var command = 'M';
            var index = 0; // posição do número dentro do grupo de parâmetros do comando atual

            foreach (Match m in Token.Matches(data))
            {
                var t = m.Value;
                if (char.IsLetter(t[0]))
                {
                    command = t[0];
                    index = 0;
                    sb.Append(t).Append(' ');
                    continue;
                }

                var value = double.Parse(t, CultureInfo.InvariantCulture);
                var isArcFlagOrRotation = (command is 'A' or 'a') && (index % 7) is 2 or 3 or 4;
                sb.Append((isArcFlagOrRotation ? value : value * scale).ToString("0.####", CultureInfo.InvariantCulture)).Append(' ');
                index++;
            }

            return sb.ToString();
        }
    }
}
