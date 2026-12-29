# MyFinance

Aplicação web de controle financeiro pessoal, para cadastrar um plano de contas e registrar receitas e despesas.

Projeto do curso de Pós-Graduação em Engenharia de Software da PUC-MG.

## Funcionalidades

- **Plano de contas:** listar, cadastrar, editar e excluir itens, classificados como receita ou despesa.
- **Transações:** listar, registrar, editar e excluir lançamentos com histórico, data, valor e plano de conta.

## Tecnologias

- C# e .NET 11
- ASP.NET Core MVC
- Entity Framework Core 11
- SQL Server Express
- Bootstrap

## Arquitetura

A solução é dividida em quatro projetos:

| Projeto | Responsabilidade |
| --- | --- |
| `myfinance-web-dotnet` | Interface web: controllers, models e views |
| `myfinance-web-dotnet-service` | Serviços de plano de contas e transações |
| `myfinance-web-dotnet-infra` | Acesso ao banco de dados com o `MyFinanceDbContext` |
| `myfinance-web-dotnet-domain` | Entidades `PlanoConta` e `Transacao` |

## Como executar

### Pré-requisitos

- [SDK do .NET 11](https://dotnet.microsoft.com/pt-br/download/dotnet/11.0)
- [SQL Server Express](https://www.microsoft.com/sql-server/sql-server-downloads)
- [SQL Server Management Studio (SSMS)](https://aka.ms/ssms), ou outro cliente SQL

### 1. Clonar o repositório

```powershell
git clone https://github.com/rhuan-kowic/myfinance-web-dotnet.git
cd myfinance-web-dotnet
```

### 2. Criar o banco de dados

No SSMS, conecte-se a `.\SQLEXPRESS` e execute:

```sql
CREATE DATABASE myfinance;
GO

USE myfinance;
GO

CREATE TABLE PlanoConta (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Descricao VARCHAR(100) NOT NULL,
    Tipo CHAR(1) NOT NULL CHECK (Tipo IN ('R', 'D'))
);

CREATE TABLE Transacao (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Historico VARCHAR(200) NOT NULL,
    Data DATETIME2 NOT NULL,
    Valor DECIMAL(18,2) NOT NULL,
    PlanoContaId INT NOT NULL,
    CONSTRAINT FK_Transacao_PlanoConta
        FOREIGN KEY (PlanoContaId) REFERENCES PlanoConta (Id)
);
GO
```

No campo `Tipo`, `R` é receita e `D` é despesa.

### 3. Conferir a conexão

A aplicação usa a instância `.\SQLEXPRESS` com autenticação do Windows. Se a sua for diferente, altere a string de conexão em `myfinance-web-dotnet-infra/MyFinanceDbContext.cs`.

### 4. Rodar a aplicação

Na raiz do repositório:

```powershell
dotnet run --project myfinance-web-dotnet
```

Acesse http://localhost:5186 e cadastre um plano de conta antes de registrar a primeira transação.
