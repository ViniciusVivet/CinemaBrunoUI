🎬 Aula — CinemaBrunoUI (C# + Avalonia)

Aplicação gráfica moderna para ensino prático de desenvolvimento .NET

🎯 1) Objetivos da Aula

Ao final desta aula, o aluno será capaz de:

Evoluir de um programa console para uma interface gráfica real usando Avalonia UI.

Entender DataContext, ItemsSource e o mecanismo de binding.

Usar ObservableCollection e INotifyPropertyChanged para atualizar a interface automaticamente.

Persistir dados em arquivo JSON, igual a aplicações reais.

Trabalhar com eventos assíncronos (await ShowDialog) sem travar a UI.

Navegar por uma aplicação estruturada em camadas profissionais:
UI → Models → Services.

Compreender como um CRUD completo funciona em interface gráfica moderna.

🧰 2) Pré-requisitos

.NET SDK 9+
 instalado
Verifique com:

dotnet --version


VS Code ou Cursor com extensão C#

Windows (Avalonia Desktop roda melhor no Windows em ambiente de aula)

🗂️ 3) Arquitetura do Projeto
App.axaml

Define tema escuro (Fluent Dark)

Importa estilos do DataGrid

Carrega a aplicação

MainWindow.axaml

Estrutura visual da janela principal

DataGrid (lista de filmes)

Botões: Adicionar, Editar, Remover

Contador de filmes (TotalFilmes)

Interface moderna, responsiva e limpa

MainWindow.axaml.cs

Define DataContext

Conecta o DataGrid à coleção de filmes

Implementa ações:

AdicionarFilmeAsync()

EditarFilmeAsync()

RemoverFilmeAsync()

Implementa propriedade TotalFilmes com notificação

Faz persistência automática após mudanças

EditMovieWindow.axaml / .cs

Janela modal de edição/adição

Campos: Título, Ano, Gênero

Validação básica

Devolve o objeto Filme ao fechar (Close(filme))

Models/Filme.cs

Modelo com propriedades notificáveis via INotifyPropertyChanged

Faz com que o DataGrid atualize na hora ao alterar dados

Services/Database.cs

Centraliza acesso a dados

Carrega e salva filmes.json automaticamente

Usa ObservableCollection, permitindo atualização em tempo real na UI

DialogHelpers.cs

Mensagens simples de alerta/erro

CinemaBrunoUI.csproj

Declara dependências Avalonia + DataGrid

Configura o app como WinExe

▶️ 4) Como rodar
dotnet restore
dotnet build
dotnet run


O arquivo filmes.json é criado automaticamente na raiz do projeto.
Na primeira execução, seeds são adicionados.

🧠 5) Conceitos-Chave Aprendidos na Aula
Binding

Faz ligação automática da interface com o código

Exemplo:

ItemsSource="{Binding Filmes}"

ObservableCollection

Notifica o DataGrid quando itens são adicionados/removidos

INotifyPropertyChanged

Atualiza UI quando propriedades mudam
(tanto no modelo Filme quanto no contador TotalFilmes)

Persistência JSON

Com System.Text.Json

Salva ao alterar dados

Carrega ao iniciar o programa

Eventos assíncronos

Gráfico NATIVO do Avalonia não trava a UI

Exemplo:

var filme = await new EditMovieWindow().ShowDialog<Filme>(this);

Validação

Campos obrigatórios

Ano numérico

Tema/estilos

Fluent Dark

DataGrid estilizado

🖥️ 6) Fluxo do Usuário na UI

Abrir app → carrega filmes.json ou preenche seeds

Clicar Adicionar → abre modal → validar → salvar

Clicar Editar → preenche modal → alterar → salvar

Clicar Remover → exclui da lista, salva JSON

Contador TotalFilmes atualiza automaticamente

📝 7) Exercícios Guiados (para alunos avançarem)

Adicionar campo Diretor no modelo, modal e DataGrid

Criar filtro de busca em tempo real

Ordenação clicando no cabeçalho do DataGrid

Alternar tema claro/escuro

Mensagens de erro no modal (exibir DialogHelper)

Paginação manual (10 em 10 itens)

Exportar filmes para .csv

Criar botão “Duplicar filme”

🚀 8) Próximos Passos (Aula 3)

Migrar da arquitetura simples para MVVM real

Separar ViewModel e Commands

Testes unitários da camada de serviço

Substituir JSON por API REST

Adicionar internacionalização (pt-BR / en-US)

Aplicar Dependency Injection (DI)

🔗 9) Referências úteis

Avalonia UI Docs: https://docs.avaloniaui.net

System.Text.Json:
https://learn.microsoft.com/dotnet/standard/serialization/system-text-json-overview

ObservableCollection:
https://learn.microsoft.com/dotnet/api/system.collections.objectmodel.observablecollection-1

INotifyPropertyChanged:
https://learn.microsoft.com/dotnet/api/system.componentmodel.inotifypropertychanged

🎓 Vantagens dessa Aula

Estrutura real de empresa

Conceitos modernos de UI reativa

Persistência real

Arquitetura pronta para MVVM

Exercícios suficientes para 2–4 semanas de estudo

Material perfeito para início de portfólio

Ideal para vaga de estágio ou dev júnior