using System.Collections.Specialized;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Avalonia.Controls;
using CinemaBrunoUI.Models;
using CinemaBrunoUI.Services;

namespace CinemaBrunoUI;

public partial class MainWindow : Window, INotifyPropertyChanged
{
    private readonly Database _db = new();

    public MainWindow()
    {
        InitializeComponent();
        DataContext = _db;
        FilmesGrid.ItemsSource = _db.Filmes;
        _db.Filmes.CollectionChanged += FilmesChanged;
    }

    private async void Adicionar_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var janela = new EditMovieWindow();
        var filme = await janela.ShowDialog<Filme?>(this);
        if (filme is null) return;
        _db.Salvar(filme);
        RefreshGrid();
        OnPropertyChanged(nameof(TotalFilmes));
    }

    private async void Editar_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (FilmesGrid.SelectedItem is not Filme selecionado)
            return;

        var janela = new EditMovieWindow(selecionado);
        var filme = await janela.ShowDialog<Filme?>(this);
        if (filme is null) return;
        _db.Salvar(filme, selecionado);
        RefreshGrid();
        OnPropertyChanged(nameof(TotalFilmes));
    }

    private async void Remover_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (FilmesGrid.SelectedItem is not Filme selecionado)
            return;

        _db.Remover(selecionado);
        RefreshGrid();
        await DialogHelpers.ShowInfo("Filme removido.");
        OnPropertyChanged(nameof(TotalFilmes));
    }

    private void RefreshGrid()
    {
        // Força o DataGrid a reavaliar a coleção
        FilmesGrid.ItemsSource = null;
        FilmesGrid.ItemsSource = _db.Filmes;
    }

    private void FilmesChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        OnPropertyChanged(nameof(TotalFilmes));
    }

    public string TotalFilmes => $"Total de filmes: {_db.Filmes.Count}";

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}