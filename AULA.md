## Aula: CinemaBrunoUI (C# + Avalonia)

### 1) Objetivo da aula
- Migrar do console para UI em C# usando Avalonia.
- Introduzir binding (DataContext/ItemsSource), ObservableCollection, INotifyPropertyChanged.
- Persistir dados em JSON local.
- Trabalhar com eventos assíncronos e modais.
- Mostrar estrutura em camadas (UI, Models, Services).

### 2) Pré-requisitos
- .NET SDK instalado (`dotnet --version`).
- VS Code/Cursor (ou outro editor) com extensões C#.
- Windows (para rodar Avalonia Desktop).

### 3) Estrutura do projeto (o que cada arquivo faz)
- `App.axaml`: tema dark e estilo do DataGrid (Fluent).
- `MainWindow.axaml`: layout da janela principal (DataGrid + botões + contador).
- `MainWindow.axaml.cs`: DataContext, ItemsSource, handlers async de Adicionar/Editar/Remover, propriedade `TotalFilmes` com INotifyPropertyChanged.
- `EditMovieWindow.axaml`: UI do modal de filme (título/ano/gênero).
- `EditMovieWindow.axaml.cs`: validação, cria/retorna `Filme`, fecha com `Close(filme)`.
- `Models/Filme.cs`: modelo com INotifyPropertyChanged (atualiza UI ao editar).
- `Services/Database.cs`: carrega/salva `filmes.json` na raiz; ObservableCollection para notificar o grid.
- `DialogHelpers.cs`: diálogo simples de informação.
- `CinemaBrunoUI.csproj`: dependências Avalonia + DataGrid.

### 4) Como rodar
```bash
dotnet restore
dotnet build
dotnet run
```
O `filmes.json` é criado/atualizado na raiz do projeto. Seeds aparecem na primeira execução.

### 5) Conceitos-chave na prática
- Binding: `ItemsSource="{Binding Filmes}"`, `DataContext = _db`, propriedade `TotalFilmes`.
- ObservableCollection: notifica o DataGrid em add/remove.
- INotifyPropertyChanged: propriedades de `Filme` e `TotalFilmes` avisam a UI.
- Persistência JSON: `Database` serializa/desserializa `filmes.json` com `System.Text.Json`.
- Eventos assíncronos: `await ShowDialog<Filme?>` no modal, sem travar UI.
- Validação básica: checar campos obrigatórios e ano numérico.
- Tema/estilos: `RequestedThemeVariant="Dark"` e `StyleInclude` do DataGrid.

### 6) Fluxo da UI
1. Abrir app → carrega `filmes.json` ou seeds.
2. Adicionar → abre modal, valida, retorna `Filme`, adiciona à coleção e salva no JSON.
3. Editar → carrega selecionado no modal, salva alterações, persiste.
4. Remover → tira da coleção, persiste, mostra aviso.
5. `TotalFilmes` reflete a contagem em tempo real.

### 7) Exercícios guiados
1) Adicionar campo “Diretor” no `Filme`, modal e DataGrid.
2) Criar busca por título/gênero (TextBox + filtro na coleção).
3) Ordenar por ano ao clicar no cabeçalho do grid.
4) Alternar tema claro/escuro (toggle que muda ThemeVariant).
5) Validar ano (intervalo, ex.: 1900–2100) e mostrar mensagem no modal.
6) Paginação simples (pular blocos de 10 itens).

### 8) Próximos passos (Aula 3)
- Refatorar para MVVM completo (ViewModels e Commands).
- Injetar serviço de dados (interface para trocar JSON por API).
- Testes unitários da camada de serviço.
- Internacionalização (pt-BR/en).

### 9) Referências rápidas
- Avalonia docs: https://docs.avaloniaui.net/
- System.Text.Json: https://learn.microsoft.com/dotnet/standard/serialization/system-text-json-overview
- ObservableCollection/INotifyPropertyChanged: https://learn.microsoft.com/dotnet/api/system.collections.objectmodel.observablecollection-1

