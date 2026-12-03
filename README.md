# Sistema de Papelaria

Sistema desktop de gerenciamento de papelaria (estoque, vendas, clientes, fornecedores e usuários), desenvolvido como **Atividade Final** da disciplina **Programação Visual** (Uni9, 2026/1).

## Integrantes

| Nome | RA |
|------|----|
| Gutemberg Barbosa Ribeiro da Silva | 924108411 |

## Objetivo do sistema

Permitir o gerenciamento completo das operações de uma papelaria: cadastro de produtos e categorias, controle de estoque (entradas, saídas e alerta de estoque baixo), registro de vendas com baixa automática de estoque, promoções, clientes, fornecedores e usuários com perfis de acesso.

## Tecnologias

- C# 12 / .NET 8 — Windows Forms
- MySQL 8 (acesso via [MySqlConnector](https://www.nuget.org/packages/MySqlConnector), instalado automaticamente pelo NuGet)
- Arquitetura em camadas: `Models`, `DAO`, `Forms`, `Data` (classe de conexão) e `Util`
- Git / GitHub

## Estrutura do repositório

```
database/
  01_schema.sql         # criação do banco: 14 tabelas, chaves, restrições, views
  02_dados_teste.sql    # massa de teste para demonstração
docs/
  Modelagem_Papelaria.pdf   # MER + modelo físico + dicionário de dados
  img/                      # diagramas (PNG)
  gerar_diagramas.py, montar_pdf.py   # scripts que geram os diagramas/PDF
src/
  PapelariaApp.sln
  PapelariaApp/
    Data/      # Conexao.cs (lê appsettings.json), extensões do DataReader
    Models/    # entidades
    DAO/       # acesso a dados (SQL parametrizado, transações)
    Forms/     # telas Windows Forms
    Util/      # validações, hash de senha, sessão/permissões
```

## Modelo do banco de dados

Documentação completa em [`docs/Modelagem_Papelaria.pdf`](docs/Modelagem_Papelaria.pdf).

![MER](docs/img/mer.png)

![Modelo físico](docs/img/modelo_fisico.png)

O banco tem **14 tabelas** e **4 relacionamentos N:N**: `vendas ↔ produtos` (itens_venda), `pedidos_compra ↔ produtos` (itens_pedido_compra), `produtos ↔ fornecedores` (produto_fornecedor) e `promocoes ↔ produtos` (promocao_produto).

## Passo a passo de instalação

### Pré-requisitos
- Windows 10/11
- [Visual Studio 2022](https://visualstudio.microsoft.com/) com a carga de trabalho **Desenvolvimento para desktop com .NET** (ou o .NET 8 SDK)
- [MySQL Server 8](https://dev.mysql.com/downloads/mysql/) (e opcionalmente o MySQL Workbench)

### 1. Baixar o projeto
```bash
git clone <URL-DO-REPOSITORIO>
cd <pasta-do-repositorio>
```

## Passo a passo para criar o banco

Com o MySQL em execução, rode os dois scripts **nesta ordem**:

```bash
mysql -u root -p < database/01_schema.sql
mysql -u root -p < database/02_dados_teste.sql
```

Ou, no MySQL Workbench: *File → Open SQL Script* → execute `01_schema.sql` e depois `02_dados_teste.sql`.

> O `01_schema.sql` recria o banco `papelaria` do zero (`DROP DATABASE IF EXISTS`). Não execute em um banco que tenha dados que você queira manter.

## Passo a passo para executar

1. Abra `src/PapelariaApp.sln` no Visual Studio.
2. Edite `src/PapelariaApp/appsettings.json` e informe a senha do seu MySQL:
   ```json
   { "ConnectionString": "Server=localhost;Port=3306;Database=papelaria;User ID=root;Password=SUA_SENHA;CharSet=utf8mb4;" }
   ```
3. Pressione **F5** (o NuGet restaura o MySqlConnector automaticamente).

Ou pela linha de comando: `dotnet run --project src/PapelariaApp`.

### Usuários de teste

| Login | Senha | Perfil |
|-------|-------|--------|
| `admin` | `admin123` | ADMIN (acesso total) |
| `vendedor` | `vend123` | VENDEDOR (clientes, vendas, histórico, consulta de estoque) |
| `estoque` | `estq123` | ESTOQUISTA (produtos, categorias, fornecedores, estoque) |

## Funcionalidades

- Login com senha protegida (SHA-256 + salt) e permissões por perfil
- CRUD de clientes, produtos, fornecedores, categorias e usuários
- Controle de estoque: saldo, filtros por categoria, produtos com estoque baixo (destacados), entrada e saída manual com histórico
- Registro de venda com cálculo automático do total, aplicação de promoções vigentes e **baixa automática do estoque**
- Pesquisa de clientes e produtos; filtro por categoria
- Histórico de vendas por período, itens de cada venda, produtos mais vendidos, ticket médio e exportação para CSV
- Tela principal com dashboard (vendas e faturamento do dia/mês, estoque baixo, mais vendidos)

## Requisitos técnicos atendidos

- SQL **parametrizado** em todos os DAOs; tratamento de exceções e validação de campos obrigatórios
- **Transações** nas operações críticas (venda, movimentação de estoque, cadastro de produto) com `SELECT ... FOR UPDATE`
- Separação entre interface (Forms) e acesso a dados (DAO)
- Integridade: PK/FK, UNIQUE, CHECK, exclusão lógica para preservar histórico
- Massa de teste para demonstração

## Screenshots

**Login** (autenticação com perfis de acesso)

![Login](docs/screenshots/01_login.png)

**Painel principal** (indicadores, produtos mais vendidos e estoque baixo)

![Painel](docs/screenshots/02_painel.png)

**Cadastro de produtos** (CRUD com busca, filtro por categoria e estoque mínimo)

![Produtos](docs/screenshots/03_produtos.png)

**Controle de estoque** (saldo, itens com estoque baixo em destaque, entrada/saída e histórico de movimentações)

![Estoque](docs/screenshots/04_estoque.png)

**Nova venda** (carrinho com cálculo automático e promoções aplicadas: -20% no Cartucho Preto e -10% no Mouse Pad)

![Nova venda](docs/screenshots/05_nova_venda.png)

**Histórico e relatório de vendas** (vendas por período, itens da venda, produtos mais vendidos, faturamento e ticket médio)

![Histórico de vendas](docs/screenshots/06_historico_vendas.png)
