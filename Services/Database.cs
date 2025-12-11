using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using CinemaBrunoUI.Models;

namespace CinemaBrunoUI.Services;

/// <summary>
/// Simples "banco" em memória para a aula.
/// </summary>
public class Database
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true
    };

    public ObservableCollection<Filme> Filmes { get; }

    public Database()
    {
        _filePath = ObterCaminhoNaRaiz();
        Filmes = CarregarDoArquivo();
        if (Filmes.Count == 0)
        {
            Filmes.Add(new Filme { Titulo = "Interestelar", Ano = 2014, Genero = "Ficção" });
            Filmes.Add(new Filme { Titulo = "Cidade de Deus", Ano = 2002, Genero = "Drama" });
            SalvarNoArquivo();
        }
        Filmes.CollectionChanged += (_, _) => SalvarNoArquivo();
    }

    private static string ObterCaminhoNaRaiz()
    {
        var baseDir = AppContext.BaseDirectory;
        var raiz = Path.GetFullPath(Path.Combine(baseDir, "..", "..", ".."));
        return Path.Combine(raiz, "filmes.json");
    }

    public void Salvar(Filme filme, Filme? original = null)
    {
        if (original is null)
        {
            Filmes.Add(filme);
            // CollectionChanged já persiste
            return;
        }

        original.Titulo = filme.Titulo;
        original.Ano = filme.Ano;
        original.Genero = filme.Genero;
        SalvarNoArquivo();
    }

    public void Remover(Filme filme)
    {
        Filmes.Remove(filme);
        // CollectionChanged já persiste
    }

    private ObservableCollection<Filme> CarregarDoArquivo()
    {
        try
        {
            if (!File.Exists(_filePath))
                return new ObservableCollection<Filme>();

            var json = File.ReadAllText(_filePath);
            var lista = JsonSerializer.Deserialize<List<Filme>>(json, _jsonOptions) ?? new List<Filme>();
            return new ObservableCollection<Filme>(lista);
        }
        catch
        {
            return new ObservableCollection<Filme>();
        }
    }

    private void SalvarNoArquivo()
    {
        try
        {
            var json = JsonSerializer.Serialize(Filmes, _jsonOptions);
            File.WriteAllText(_filePath, json);
        }
        catch
        {
            // para aula, silenciosamente ignora; em produção logaria
        }
    }
}
