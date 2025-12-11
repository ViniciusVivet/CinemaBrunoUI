🎬 CinemaBrunoUI — Aplicação Pedagógica em C# + Avalonia

Aplicação criada para ensinar desenvolvimento moderno em C#/.NET, mostrando a evolução natural do terminal para uma interface gráfica real usando Avalonia UI.

O projeto apresenta um CRUD de filmes com binding, validação, persistência em JSON e uma interface escura estilizada.
Tudo foi estruturado de forma clara para facilitar o estudo e replicar práticas comuns de projetos reais — mas com foco educacional.

Este repositório serve como apoio para aulas, prática guiada e experimentação dos alunos.

📸 Prints da Aplicação


Tela principal com o DataGrid -
![Tela principal](docs/print-lista.png)


Janela de edição/adição de filmes
![Janela de edição](docs/print-editar.png)


(Dica: Prints deixam o repositório muito mais convidativo e profissional.)

🧰 Tecnologias Utilizadas

.NET 9 / C# 12

Avalonia UI (Fluent Theme, DataGrid)

Binding e MVVM-lite (DataContext, ItemsSource)

ObservableCollection + INotifyPropertyChanged

Persistência em JSON (filmes.json na raiz)

Executável multi-plataforma

Desenvolvido em VS Code / Cursor IDE, executado via CLI (dotnet)

🎓 Objetivos Pedagógicos

Este projeto foi criado para ensinar alunos a:

⭐ Fundamentos de UI moderna em C#

Como funciona o DataContext

Como um DataGrid consome dados via ItemsSource

Como eventos (cliques, handlers) conversam com a interface

⭐ Notificação e atualização de dados

Uso de ObservableCollection para atualizar a UI automaticamente

Uso de INotifyPropertyChanged para propriedades derivadas como TotalFilmes

⭐ Persistência simples e prática

Salvar e carregar arquivos JSON com System.Text.Json

Entender ciclo de vida das mudanças: adicionar → coleção avisa → JSON persiste

⭐ Arquitetura organizada

Models → dados

Services → lógica de acesso (JSON)

UI (XAML + code-behind) → telas e comportamento

⭐ Evolução natural: do terminal para UI

Isso ajuda alunos a entenderem como o mesmo conceito (CRUD) é aplicado em camadas diferentes.

▶️ Como Rodar
dotnet restore
dotnet build
dotnet run


O arquivo filmes.json será criado automaticamente na raiz na primeira execução, com alguns filmes de exemplo.

🗂️ Estrutura do Projeto
CinemaBrunoUI/
│
├── Models/
│   └── Filme.cs                # Modelo com INotifyPropertyChanged
│
├── Services/
│   └── Database.cs             # Carrega e salva JSON; expõe ObservableCollection
│
├── Views /
│   ├── MainWindow.axaml        # UI principal (DataGrid + botões)
│   ├── MainWindow.axaml.cs     # Handlers, DataContext, lógica
│   ├── EditMovieWindow.axaml   # Modal de adicionar/editar
│   └── EditMovieWindow.axaml.cs
│
├── DialogHelpers.cs            # Caixa de diálogo simples
├── filmes.json                 # Persistência local
│
├── App.axaml                   # Tema escuro + estilos do DataGrid
├── CinemaBrunoUI.csproj        # Pacotes Avalonia e DataGrid
└── README.md / AULA.md / TASKS.md / CONTRIBUTING.md / LICENSE

🧪 Exercícios Sugeridos (para alunos ou forks)

Essas atividades transformam o repositório em um laboratório real de aprendizagem:

🔧 Fácil

Adicionar campo Diretor no modelo e mostrar no DataGrid

Validar o ano (somente números; intervalo aceitável)

🔎 Médio

Implementar filtro de busca por título/ano/gênero

Criar ordenação manual clicando no cabeçalho do grid

Criar mensagem de erro elegante no modal

🌗 Avançado

Alternar tema claro/escuro durante o uso

Criar sistema simples de páginas (de 10 em 10)

Implementar atalhos de teclado para adicionar/remover filmes

🚀 Próximos passos (nível estágio)

Separar UI e lógica usando padrão MVVM completo

Criar um backend Web API em .NET para substituir o JSON local

Criar testes automatizados (xUnit)

📄 Licença

MIT — uso educacional liberado.
Contribuições são bem-vindas.

🤝 Como Contribuir

Veja o arquivo CONTRIBUTING.md
 para:

Abrir issues

Criar forks

Enviar Pull Requests

Rodar o projeto localmente