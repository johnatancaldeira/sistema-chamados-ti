# Sistema de Chamados de TI

[![.NET](https://github.com/johnatancaldeira/sistema-chamados-ti/actions/workflows/dotnet.yml/badge.svg)](https://github.com/johnatancaldeira/sistema-chamados-ti/actions/workflows/dotnet.yml)

Aplicação web em **ASP.NET Core MVC (.NET 8)** para gerenciar chamados de
suporte de TI de uma instituição: abertura, acompanhamento, comentários e
resolução de problemas de hardware, software, rede e impressoras, com
solicitantes, técnicos responsáveis e setores.

Projeto de portfólio de **Johnatan Souza**, estudante de ADS na Estácio e
estagiário de TI na Prefeitura de Nova Iguaçu, com atuação na Secretaria
Municipal de Educação (SEMED). Não é um sistema oficial da Prefeitura.

> ⚠️ **Dados de exemplo:** ao rodar pela primeira vez, o banco é populado com
> dados **fictícios** (setores, solicitantes, técnicos e chamados de exemplo,
> marcados como “(exemplo)” no código em `src/SistemaChamadosTi/Data/DbInitializer.cs`).
> Eles servem apenas para demonstrar o sistema. Apague-os ou troque pelos
> dados reais antes de usar em produção.

## Do chamado aberto à resolução

Exemplo com dados fictícios: uma impressora deixa de funcionar e um setor
não consegue emitir documentos.

1. **Abrir:** em **Chamados**, crie o registro com o problema, a categoria
   **Impressora** e o status **Aberto**. Associe o setor e o solicitante.
2. **Priorizar:** marque a prioridade como **Alta** se o setor não consegue
   trabalhar. Ao iniciar o atendimento, atribua um técnico e altere o
   status para **Em atendimento**.
3. **Registrar o diagnóstico:** em **Detalhes**, adicione um comentário com
   o que foi verificado. O histórico guarda autor, mensagem e data.
4. **Resolver:** registre a solução em um comentário e, em **Editar**,
   selecione **Resolvido**. O painel reflete o novo status. Depois da
   confirmação do solicitante, o chamado pode ser marcado como **Fechado**.

## Prints do sistema

![Dashboard dos chamados](docs/dashboard.png)

![Lista de chamados](docs/chamados.png)

## O que o projeto faz

- **Dashboard** (`/`) com contagens: total, abertos, em atendimento,
  aguardando usuário, resolvidos, fechados e críticos abertos, além dos
  últimos chamados.
- **Chamados** (`/Chamados`)
  - Cadastro com título, descrição, categoria, prioridade, status,
    solicitante, técnico responsável, setor e datas de abertura/atualização.
  - Busca por título, descrição ou solicitante.
  - Filtros por status, prioridade e categoria.
  - Edição, exclusão e página de detalhes com o histórico de comentários.
- **Comentários** — linha do tempo de interações em cada chamado, com autor,
  mensagem e data; novos comentários atualizam a data de última atualização
  do chamado.
- **Solicitantes** (`/Solicitantes`) — cadastro com nome, e-mail, cargo,
  setor e status ativo.
- **Técnicos** (`/Tecnicos`) — cadastro com nome, e-mail, especialidade,
  setor e status ativo.
- **Setores** (`/Setores`) — cadastro de setores e localizações.

### Status de um chamado

| Status | Significado |
| --- | --- |
| Aberto | Aguardando atendimento |
| Em atendimento | Um técnico está trabalhando no problema |
| Aguardando usuário | Aguardando resposta ou confirmação do solicitante |
| Resolvido | Problema resolvido, aguardando confirmação |
| Fechado | Chamado encerrado |

### Prioridades

| Prioridade | Quando usar |
| --- | --- |
| Baixa | Pode esperar, sem impacto imediato |
| Média | Atrapalha o trabalho, mas há contorno |
| Alta | Impede o trabalho de um setor |
| Crítica | Sistema ou serviço essencial parado |

## Tecnologias

- ASP.NET Core MVC — .NET 8
- C# 12, Razor, Bootstrap 5
- Entity Framework Core 8 + **SQLite** (banco local, sem servidor)
- xUnit (testes do painel e do fluxo de chamados com SQLite em memória)

## Como rodar

Pré-requisitos: [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

```bash
# 1. Clone o repositório
git clone https://github.com/johnatancaldeira/sistema-chamados-ti.git
cd sistema-chamados-ti

# 2. Rode a aplicação (o banco chamados.db é criado automaticamente)
dotnet run --project src/SistemaChamadosTi

# 3. Abra no navegador
# http://localhost:5000  (a porta exata aparece no terminal)
```

### Rodar os testes

```bash
dotnet test
```

## Estrutura de pastas

```
sistema-chamados-ti/
├── SistemaChamadosTi.sln
├── README.md
├── src/
│   └── SistemaChamadosTi/
│       ├── Program.cs                 # Configuração, SQLite e seed inicial
│       ├── appsettings.json           # Connection string (Data Source=chamados.db)
│       ├── Controllers/
│       │   ├── HomeController.cs      # Dashboard
│       │   ├── ChamadosController.cs
│       │   ├── ComentariosController.cs
│       │   ├── SolicitantesController.cs
│       │   ├── TecnicosController.cs
│       │   └── SetoresController.cs
│       ├── Models/
│       │   ├── Chamado.cs             # + StatusChamado, PrioridadeChamado e CategoriaChamado
│       │   ├── Comentario.cs
│       │   ├── Solicitante.cs
│       │   ├── Tecnico.cs
│       │   ├── Setor.cs
│       │   └── DashboardViewModel.cs
│       ├── Data/
│       │   ├── AppDbContext.cs        # EF Core: DbSets e relacionamentos
│       │   └── DbInitializer.cs       # Dados de exemplo (fictícios)
│       ├── Services/
│       │   └── DashboardService.cs    # Cálculo das contagens do dashboard
│       └── Views/                     # Razor: Home, Chamados, Comentarios, Solicitantes, Tecnicos, Setores
└── tests/
    └── SistemaChamadosTi.Tests/
        ├── DashboardServiceTests.cs   # Testes das contagens do dashboard
        └── ChamadosControllerTests.cs # Resolução e histórico no SQLite
```

## Como o banco funciona

- O arquivo `chamados.db` (SQLite) é criado na pasta
  `src/SistemaChamadosTi/` na primeira execução (`EnsureCreated`).
- Para começar do zero, apague o arquivo `chamados.db` e rode novamente:
  o banco é recriado com os dados de exemplo.
- O arquivo do banco **não** vai para o Git (está no `.gitignore`).

## Próximos passos

- [ ] Autenticação de usuários (login) para restringir o acesso
- [ ] Notificação por e-mail quando um chamado mudar de status
- [ ] Anexo de arquivos (prints, fotos) no chamado
- [ ] Relatório de chamados por setor, técnico e período
- [ ] SLA: prazo de atendimento por prioridade, com alerta de atraso
- [ ] Paginação na lista de chamados
- [ ] Migrar o seed para EF Core Migrations (`dotnet ef migrations add ...`)
