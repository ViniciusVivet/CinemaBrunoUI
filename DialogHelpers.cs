using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Media;
using Avalonia.Threading;

namespace CinemaBrunoUI;

public static class DialogHelpers
{
    public static async Task ShowInfo(string mensagem, string titulo = "Info")
    {
        var top = GetTopLevel();
        if (top is null) return;
        var dialog = new Window
        {
            Title = titulo,
            Width = 360,
            Height = 140,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Content = new StackPanel
            {
                Margin = new Thickness(16),
                Children =
                {
                    new TextBlock{ Text = mensagem, TextWrapping = Avalonia.Media.TextWrapping.Wrap },
                    new Button
                    {
                        Content = "Ok",
                        HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Right,
                        Margin = new Thickness(0,12,0,0),
                    }
                }
            }
        };

        // Button fecha a janela
        if (dialog.Content is StackPanel sp && sp.Children.LastOrDefault() is Button b)
            b.Click += (_, _) => dialog.Close();

        await dialog.ShowDialog(top);
    }

    private static Window? GetTopLevel()
    {
        if (Avalonia.Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime life)
        {
            return life.MainWindow;
        }
        return null;
    }
}
