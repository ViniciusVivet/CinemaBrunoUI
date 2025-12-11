✅ Tarefas Sugeridas — Melhoria Contínua do CinemaBrunoUI

Estas tarefas servem para forks, PRs e evolução contínua do projeto.
Cada melhoria foi pensada para ensinar um conceito específico de C# + Avalonia + Arquitetura de Software.

🟩 Nível Iniciante (⭐)

Tarefas para reforçar fundamentos de UI, bindings e modelo.

 Adicionar campo “Diretor”
Update no modelo Filme, modal, grid e persistência JSON.

 Mensagens de validação no modal
Mostrar erros amigáveis: título vazio, ano inválido etc.

 Adicionar ícones nos botões
Pode usar Unicode (★ ✎ ✖) ou pacote de ícones.

🟦 Nível Intermediário (⭐⭐)

Expande comportamento da UI e lógica da aplicação.

 Implementar busca por título/gênero
TextBox com filtro aplicado sobre a ObservableCollection.

 Ordenação clicando no cabeçalho do DataGrid
Ex.: ordenar por ano ou título.

 Alternar tema claro/escuro
Um toggle que muda RequestedThemeVariant em tempo real.

 Paginação simples (10 em 10 itens)
Criar botões “Próximo” e “Anterior”.

🟥 Nível Avançado (⭐⭐⭐)

Tarefas que aproximam o projeto de padrões reais de produção.

 Tela de login (fake)
Somente UI; autenticação fictícia para treino de navegação.

 Internacionalização (pt-BR / en-US)
Carregar strings de UI a partir de arquivos de recurso.

 Log de erros persistente
Criar um serviço de log: registra erros da persistência JSON.

 Undo simples para remoção
Remover → mostrar snackbar com “Desfazer”.

 Exportar lista para CSV
Adicionar botão “Exportar”, salva filmes.csv.

🧠 Tarefas para quem quer ir além (Mentoria Orbitus)

Essas não são obrigatórias, mas preparam o aluno para vaga de estágio/júnior.

 Migrar UI para MVVM completo
Criar ViewModels, Commands, separar regras da View.

 Tornar Database uma interface (IDatabase)
Permite trocar JSON por API no futuro.

 Criar testes unitários da camada de serviço
xUnit, NUnit ou MSTest.

 Criar uma API REST fake com JSON Server
E conectar o app em vez do arquivo local.

📌 Como enviar contribuições

Faça fork do repositório

Crie um branch novo:

git checkout -b feature/nome-da-tarefa


Faça as alterações

Abra um Pull Request seguindo as guidelines do CONTRIBUTING.md

❤️ Obrigado por contribuir!

Cada tarefa concluída melhora o projeto e evolui sua habilidade como dev C#.
Esse repositório nasceu para ser um laboratório de aprendizado — sinta-se em casa.