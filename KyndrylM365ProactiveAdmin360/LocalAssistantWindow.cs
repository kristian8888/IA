using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Kyndryl.M365.ProactiveAdmin360;

public sealed class LocalAssistantWindow : Window
{
    private readonly string _context;
    private readonly TextBox _conversation;
    private readonly TextBox _question;
    private readonly Button _send;

    public LocalAssistantWindow(string context)
    {
        _context = string.IsNullOrWhiteSpace(context) ? string.Empty : context;
        Title = "Asistente de datos · Kyndryl M365 Proactive Admin 360";
        Width = 980; Height = 760; MinWidth = 700; MinHeight = 560;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
        Background = new SolidColorBrush(Color.FromRgb(10, 17, 27));

        var root = new DockPanel { Margin = new Thickness(22) };
        var header = new StackPanel { Margin = new Thickness(0, 0, 0, 14) };
        header.Children.Add(new TextBlock { Text = "Asistente de datos M365", FontSize = 25, FontWeight = FontWeights.SemiBold, Foreground = Brushes.White });
        header.Children.Add(new TextBlock { Text = "Sin instalaciones, sin Internet y sin enviar información fuera del equipo. Responde únicamente con los datos consultados por esta aplicación.", Foreground = Brushes.LightGray, Margin = new Thickness(0, 5, 0, 0) });
        DockPanel.SetDock(header, Dock.Top); root.Children.Add(header);

        var inputPanel = new DockPanel { Margin = new Thickness(0, 12, 0, 0) };
        _send = new Button { Content = "Consultar", Width = 120, Margin = new Thickness(10, 0, 0, 0), Padding = new Thickness(12), Background = new SolidColorBrush(Color.FromRgb(255, 106, 0)), Foreground = Brushes.Black, FontWeight = FontWeights.Bold };
        _send.Click += Send_Click; DockPanel.SetDock(_send, Dock.Right); inputPanel.Children.Add(_send);
        _question = new TextBox { MinHeight = 54, Padding = new Thickness(12), AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Background = new SolidColorBrush(Color.FromRgb(18, 30, 43)), Foreground = Brushes.White, BorderBrush = new SolidColorBrush(Color.FromRgb(38, 56, 73)) };
        _question.KeyDown += (s, e) => { if (e.Key == System.Windows.Input.Key.Enter && !System.Windows.Input.Keyboard.Modifiers.HasFlag(System.Windows.Input.ModifierKeys.Shift)) { e.Handled = true; AnswerQuestion(); } };
        inputPanel.Children.Add(_question); DockPanel.SetDock(inputPanel, Dock.Bottom); root.Children.Add(inputPanel);

        _conversation = new TextBox { IsReadOnly = true, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Padding = new Thickness(15), FontSize = 13, Background = new SolidColorBrush(Color.FromRgb(18, 30, 43)), Foreground = new SolidColorBrush(Color.FromRgb(220, 230, 238)), BorderBrush = new SolidColorBrush(Color.FromRgb(38, 56, 73)) };
        _conversation.Text = "ASISTENTE DE DATOS PREPARADO\n\nPregúntame por la información que ya hayas consultado en los módulos: salud de servicios, usuarios, SharePoint, licencias o auditoría.\n\nNota: este asistente busca y relaciona datos locales; no es un modelo generativo como ChatGPT. Si no encuentra evidencias, te lo indicará.\n";
        root.Children.Add(_conversation); Content = root;
    }

    private void Send_Click(object sender, RoutedEventArgs e) => AnswerQuestion();

    private void AnswerQuestion()
    {
        var question = _question.Text.Trim();
        if (question.Length == 0) return;
        _question.Clear();
        var answer = FindAnswer(question);
        _conversation.AppendText("\n\nTÚ: " + question + "\n\nASISTENTE: " + answer + "\n");
        _conversation.CaretIndex = _conversation.Text.Length;
        _conversation.ScrollToEnd();
    }

    private string FindAnswer(string question)
    {
        if (string.IsNullOrWhiteSpace(_context))
            return "Todavía no hay datos recopilados en esta sesión. Primero abre los módulos del panel y consulta la información de Microsoft 365. Después podré buscar en esos resultados.";

        var questionTerms = Tokenize(question).Where(t => t.Length >= 3).Distinct().ToArray();
        if (questionTerms.Length == 0)
            return "Formula una pregunta concreta sobre los datos recopilados, por ejemplo: «¿Qué servicios están degradados?» o «¿Qué licencias aparecen?».";

        var lines = _context.Split(new[] { '\\r', '\\n' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(line => line.Trim())
            .Where(line => line.Length > 2)
            .Distinct()
            .ToArray();

        var scored = lines.Select(line =>
        {
            var normalized = Normalize(line);
            int score = questionTerms.Count(term => normalized.Contains(term, StringComparison.Ordinal));
            return new { Line = line, Score = score };
        })
        .Where(x => x.Score > 0)
        .OrderByDescending(x => x.Score)
        .ThenBy(x => x.Line.Length)
        .Take(18)
        .ToArray();

        if (scored.Length == 0)
            return "No encuentro información que responda a esa pregunta en los datos recopilados por la aplicación. Consulta primero el módulo correspondiente o actualiza sus datos. No voy a completar la respuesta con información externa.";

        var evidence = string.Join("\n", scored.Select(x => "• " + (x.Line.Length > 500 ? x.Line[..500] + "…" : x.Line)));
        return "He encontrado estos datos relacionados en las consultas de esta sesión:\n\n" + evidence +
               "\n\nConclusión: estos son los resultados disponibles que coinciden con tu pregunta. Si necesitas un dato que no aparece aquí, actualiza el módulo correspondiente.";
    }

    private static IEnumerable<string> Tokenize(string value) =>
        Regex.Split(Normalize(value), @"[^a-z0-9]+").Where(x => x.Length > 0);

    private static string Normalize(string value)
    {
        var decomposed = value.ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder(decomposed.Length);
        foreach (var ch in decomposed)
            if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                builder.Append(ch);
        return builder.ToString().Normalize(NormalizationForm.FormC);
    }
}
