# Agenda de Compromissos (C# Windows Forms + SQL Server)

Aplicação desktop desenvolvida em **C# Windows Forms (.NET Framework 4.7.2)** para agendamento, consulta, edição e exclusão de compromissos integrados ao **SQL Server**.

## Principais Recursos

- Listagem automática de compromissos cadastrados ao iniciar a aplicação
- Cadastro de compromissos com nome, data/hora de início e fim e local
- Consulta de compromissos por data específica (com consulta parametrizada)
- Edição e exclusão de registros diretamente pela interface
- Backup do banco de dados incluído (`agenda.bak`) para restauração rápida

## Tecnologias Utilizadas

- C# / .NET Framework 4.7.2
- Windows Forms
- Microsoft SQL Server (`System.Data.SqlClient`)
- Visual Studio

## Estrutura do Banco de Dados

O banco `agenda` utiliza a tabela `tab_compromissos`, com as colunas:

| Coluna | Descrição |
|---|---|
| `id_compromisso` | Identificador único do compromisso (PK, `IDENTITY`) |
| `nome` | Título/descrição do compromisso |
| `data_inicio` | Data inicial (`DATE`/`DATETIME`) |
| `data_fim` | Data final (`DATE`/`DATETIME`) |
| `hora_inicio` | Horário de início |
| `hora_fim` | Horário de término |
| `local` | Local do compromisso |

## Pré-requisitos

- Windows com Visual Studio (suporte a .NET Framework 4.7.2)
- SQL Server (ex.: SQL Server Express) e SQL Server Management Studio (SSMS)

## Como Configurar o Banco de Dados e Executar

1. **Restaure o banco de dados:**
   - Abra o **SQL Server Management Studio (SSMS)** e conecte-se à sua instância.
   - Clique com o botão direito em **Databases → Restore Database...**.
   - Selecione **Device**, aponte para o arquivo [`agenda.bak`](./agenda.bak) e conclua a restauração para o banco `agenda`.

2. **Configure a conexão:**
   - Copie `Classes/Conexao.example.cs` para `Classes/Conexao.cs`.
   - Substitua `_servidor`, `_baseDeDados`, `_usuario` e `_senha` pelas credenciais da sua instância SQL Server.
   - *Observação:* `Classes/Conexao.cs` está no `.gitignore` para proteger credenciais locais.

3. **Execute o projeto:**
   - Abra `Calendario.slnx` (ou `Calendario.csproj`) no Visual Studio.
   - Pressione **F5** para compilar e iniciar a aplicação.

## Estrutura do Projeto

```text
Calendario/
├── Classes/
│   ├── Compromisso.cs       # CRUD e consultas na tabela tab_compromissos
│   └── Conexao.example.cs   # Modelo de conexão com SQL Server (copie para Conexao.cs)
├── Telas/
│   └── frmPrincipal.cs      # Interface principal da agenda
├── agenda.bak               # Backup do banco de dados SQL Server
├── Calendario.csproj        # Arquivo do projeto .NET
├── Calendario.slnx          # Solução Visual Studio
└── Program.cs               # Ponto de entrada da aplicação
```

## Licença

Projeto desenvolvido para fins de estudo e portfólio.
