# Sistema de Papelaria

Sistema desktop de gerenciamento de papelaria (estoque, vendas, clientes, fornecedores e usuários).

## Integrantes

| Nome | RA |
|------|----|
| Gutemberg Barbosa Ribeiro da Silva | 924108411 |

## O que o sistema faz

A ideia é cobrir o básico de uma papelaria:

- Cadastro de produtos, categorias, clientes, fornecedores e usuários
- Controle de estoque, com entrada e saída e um aviso para os produtos que estão acabando
- Venda com baixa automática no estoque (o total é calculado sozinho e as promoções em vigor entram no desconto)
- Histórico de vendas por período, com relatório e exportação para CSV
- Uma tela inicial com os números principais do dia e do mês
- Três tipos de usuário (administrador, vendedor e estoquista), cada um com acesso só ao que precisa

## Tecnologias

- C# com .NET 8 e Windows Forms
- MySQL 8 (a conexão usa o pacote MySqlConnector, que o NuGet baixa sozinho)
- Código separado em camadas: `Models`, `DAO`, `Forms`, `Data` (conexão) e `Util`
- Git e GitHub

## Como o projeto está organizado

```
database/
  01_schema.sql         cria o banco: 14 tabelas, chaves, restrições e views
  02_dados_teste.sql    dados de exemplo para testar
docs/
  Modelagem_Papelaria.pdf   MER, modelo físico e dicionário de dados
  img/                      diagramas
  screenshots/              prints do sistema
src/
  PapelariaApp.sln
  PapelariaApp/
    Data/      conexão com o banco (lê o appsettings.json)
    Models/    as classes (Produto, Cliente, Venda...)
    DAO/       os comandos SQL de cada cadastro
    Forms/     as telas
    Util/      validações, senha e permissões
```

## Modelo do banco de dados

O PDF com a modelagem completa está em [`docs/Modelagem_Papelaria.pdf`](docs/Modelagem_Papelaria.pdf).

![MER](docs/img/mer.png)

![Modelo físico](docs/img/modelo_fisico.png)

O banco tem 14 tabelas e 4 relacionamentos muitos-para-muitos, cada um resolvido com uma tabela de ligação:

- `vendas` e `produtos`, pela tabela `itens_venda`
- `pedidos_compra` e `produtos`, pela tabela `itens_pedido_compra`
- `produtos` e `fornecedores`, pela tabela `produto_fornecedor`
- `promocoes` e `produtos`, pela tabela `promocao_produto`

## Como instalar

### O que precisa ter instalado

- Windows 10 ou 11
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (ou o Visual Studio 2022 com a carga de trabalho de desktop .NET)
- [MySQL Server 8](https://dev.mysql.com/downloads/mysql/), com a senha do usuário `root` anotada

### Baixar o projeto

```
git clone https://github.com/Gutemberg1466/sistema-papelaria.git
cd sistema-papelaria
```

Também dá para baixar o ZIP pelo botão verde **Code** do GitHub e extrair.

## Como criar o banco

Abra o cliente do MySQL (no PowerShell, vá até a pasta `bin` do MySQL, por exemplo `C:\Program Files\MySQL\MySQL Server 8.0\bin`) e entre com o `root`:

```
.\mysql.exe -u root -p --default-character-set=utf8mb4
```

No prompt `mysql>`, rode os dois scripts, **um de cada vez e nessa ordem** (troque o caminho pelo da sua pasta e use barras normais `/`):

```
source C:/caminho/do/projeto/database/01_schema.sql
source C:/caminho/do/projeto/database/02_dados_teste.sql
```

Para conferir, rode `USE papelaria; SHOW TABLES;`. Devem aparecer as 14 tabelas e mais 2 views.

Atenção: o `01_schema.sql` apaga e recria o banco `papelaria`. Não rode se já tiver dados que quer guardar.

Dica: no PowerShell não funciona o `<` para redirecionar o arquivo, por isso o `source` dentro do MySQL.

## Como executar

1. Abra o arquivo `src/PapelariaApp/appsettings.json` e coloque a senha do seu MySQL no lugar de `SUA_SENHA_AQUI`:
   ```json
   { "ConnectionString": "Server=localhost;Port=3306;Database=papelaria;User ID=root;Password=SUA_SENHA;CharSet=utf8mb4;" }
   ```
2. No PowerShell, dentro da pasta do projeto, rode:
   ```
   dotnet run --project src\PapelariaApp
   ```
   Na primeira vez ele baixa o pacote do MySQL, então precisa de internet. Se preferir o Visual Studio, abra `src/PapelariaApp.sln` e aperte F5.

### Usuários para testar

| Login | Senha | Perfil |
|-------|-------|--------|
| `admin` | `admin123` | Administrador (acessa tudo) |
| `vendedor` | `vend123` | Vendedor (clientes, vendas, histórico e consulta de estoque) |
| `estoque` | `estq123` | Estoquista (produtos, categorias, fornecedores e estoque) |

## Cuidados no código

- Os comandos SQL usam parâmetros, nunca texto colado, para evitar injeção de SQL.
- Os campos obrigatórios são validados e os erros aparecem como mensagem para o usuário.
- A venda, a baixa de estoque e o histórico são gravados numa transação só. Se faltar estoque em qualquer item, nada é gravado.
- As senhas ficam no banco como hash SHA-256 com um sal próprio de cada usuário.
- Clientes, produtos, fornecedores e usuários são inativados em vez de apagados, para não perder o histórico de vendas.

## Telas do sistema

**Login**

![Login](docs/screenshots/01_login.png)

**Painel principal** (números do dia e do mês, produtos mais vendidos e estoque baixo)

![Painel](docs/screenshots/02_painel.png)

**Cadastro de produtos** (busca, filtro por categoria e estoque mínimo)

![Produtos](docs/screenshots/03_produtos.png)

**Controle de estoque** (saldo, itens com estoque baixo em destaque, entrada e saída com histórico)

![Estoque](docs/screenshots/04_estoque.png)

**Nova venda** (carrinho com total automático e a promoção em vigor aplicada: -10% no Mouse Pad)

![Nova venda](docs/screenshots/05_nova_venda.png)

**Histórico e relatório de vendas** (vendas por período, itens de cada venda, mais vendidos, faturamento e ticket médio)

![Histórico de vendas](docs/screenshots/06_historico_vendas.png)
