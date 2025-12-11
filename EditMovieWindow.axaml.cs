using Avalonia.Controls;
using Avalonia.Interactivity;
using CinemaBrunoUI.Models;

namespace CinemaBrunoUI;

public partial class EditMovieWindow : Window
{
    public EditMovieWindow() : this(null) {}

    public EditMovieWindow(Filme? filmeExistente = null)
    {
        InitializeComponent();

        if (filmeExistente is not null)
        {
            TituloTextBox.Text = filmeExistente.Titulo;
            AnoTextBox.Text = filmeExistente.Ano.ToString();
            GeneroTextBox.Text = filmeExistente.Genero;
        }
    }

    private void Cancelar_Click(object? sender, RoutedEventArgs e)
    {
        Close(null);
    }

    private async void Salvar_Click(object? sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TituloTextBox.Text) ||
            string.IsNullOrWhiteSpace(GeneroTextBox.Text) ||
            !int.TryParse(AnoTextBox.Text, out var ano))
        {
            await DialogHelpers.ShowInfo("Preencha título, gênero e ano numérico.");
            return;
        }

        var resultado = new Filme
        {
            Titulo = TituloTextBox.Text.Trim(),
            Ano = ano,
            Genero = GeneroTextBox.Text.Trim()
        };

        Close(resultado);
    }
}
