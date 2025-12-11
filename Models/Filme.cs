using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace CinemaBrunoUI.Models;

public class Filme : INotifyPropertyChanged
{
    private string _titulo = string.Empty;
    private int _ano;
    private string _genero = string.Empty;

    public string Titulo
    {
        get => _titulo;
        set => SetField(ref _titulo, value);
    }

    public int Ano
    {
        get => _ano;
        set => SetField(ref _ano, value);
    }

    public string Genero
    {
        get => _genero;
        set => SetField(ref _genero, value);
    }

    public override string ToString() => $"{Titulo} ({Ano}) - {Genero}";

    public event PropertyChangedEventHandler? PropertyChanged;

    protected bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return false;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        return true;
    }
}
