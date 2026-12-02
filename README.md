# Sistema Gerenciador de Papelaria

## Descrição da aplicação
Aplicação desktop para gerenciar uma papelaria que vende materiais escolares, de escritório, itens de informática, livros, cadernos, canetas, impressoras e cartuchos. O sistema controla clientes, fornecedores, produtos, estoque, vendas e usuários.

## Objetivo do sistema
Centralizar as operações da papelaria em um único sistema, com controle de estoque (entradas e saídas), registro de vendas com baixa automática no estoque, histórico e relatório de vendas, e acesso por perfil de usuário.

## Tecnologias utilizadas
- C# com Windows Forms (.NET 8)
- MySQL 8.0.16 ou superior
- MySql.Data (conector oficial ADO.NET)
- Programação orientada a objetos, com as camadas Model, DAO e View
- Git e GitHub

## Integrantes
| Nome | RA / Matrícula |
|------|----------------|
| Ana Lúcia Soares de Oliveira | 324101704 |

## Modelo do banco de dados
O banco `papelaria` tem 14 tabelas. Há 4 relacionamentos N:N, resolvidos com tabelas associativas de chave primária composta: `itens_venda`, `itens_pedido_compra`, `fornecedor_produto` e `promocao_produto`.

```mermaid
erDiagram
    CATEGORIAS ||--o{ PRODUTOS : "classifica"
    PRODUTOS ||--|| ESTOQUE : "possui"
    PRODUTOS ||--o{ MOVIMENTACOES_ESTOQUE : "movimenta"
    USUARIOS ||--o{ MOVIMENTACOES_ESTOQUE : "registra"
    CLIENTES |o--o{ VENDAS : "realiza"
    USUARIOS ||--o{ VENDAS : "atende"
    VENDAS ||--|{ ITENS_VENDA : "contem"
    PRODUTOS ||--o{ ITENS_VENDA : "vendido em"
    FORNECEDORES ||--o{ PEDIDOS_COMPRA : "recebe"
    USUARIOS ||--o{ PEDIDOS_COMPRA : "emite"
    PEDIDOS_COMPRA ||--|{ ITENS_PEDIDO_COMPRA : "contem"
    PRODUTOS ||--o{ ITENS_PEDIDO_COMPRA : "comprado em"
    FORNECEDORES ||--o{ FORNECEDOR_PRODUTO : "oferece"
    PRODUTOS ||--o{ FORNECEDOR_PRODUTO : "fornecido por"
    PROMOCOES ||--o{ PROMOCAO_PRODUTO : "abrange"
    PRODUTOS ||--o{ PROMOCAO_PRODUTO : "participa de"
```

O script completo (tabelas, chaves, restrições, views e massa de teste) está em [`Database/papelaria.sql`](Database/papelaria.sql).

### Decisões de modelagem
- **Normalização (3FN):** cada dado fica em um único lugar. Categoria, fornecedor e cliente são tabelas próprias e os produtos apenas referenciam a categoria.
- **Tabelas associativas:** cada relação N:N virou uma tabela com chave primária composta (por exemplo `itens_venda(id_venda, id_produto)`), e os atributos da relação ficam nela (quantidade, preço, subtotal).
- **Preço histórico:** `itens_venda.preco_unitario` guarda o preço no momento da venda, para que mudanças futuras no cadastro não alterem vendas antigas.
- **Estoque separado dos produtos:** a tabela `estoque` (1:1 com `produtos`) guarda o saldo, e `movimentacoes_estoque` guarda o histórico de entradas e saídas, o que permite auditar o saldo.
- **Restrições:** `CHECK` para quantidades e preços, `UNIQUE` para CPF, CNPJ, login e código de barras, e `ON DELETE CASCADE` apenas onde o filho não existe sem o pai.
- **Transações:** a venda grava cabeçalho, itens, baixa no estoque e movimentação em uma única transação. Se faltar estoque, tudo é desfeito.
- **Views:** `vw_estoque_baixo` e `vw_historico_vendas` concentram as consultas usadas pelo sistema.
- **Senhas:** armazenadas como hash SHA-256, nunca em texto puro.

## Passo a passo completo para instalação
1. Instale o **.NET 8 SDK**: https://dotnet.microsoft.com/download/dotnet/8.0 (o Windows Forms só roda no Windows).
2. Instale o **MySQL Server 8.0.16 ou superior** e, opcionalmente, o MySQL Workbench.
3. Clone o repositório:
   ```bash
   git clone <URL-DO-REPOSITORIO>
   cd PapelariaApp
   ```
4. Restaure as dependências:
   ```bash
   dotnet restore
   ```

## Passo a passo para criação do banco
**Pelo MySQL Workbench:** abra `Database/papelaria.sql` e execute o script inteiro (ícone do raio).

**Pelo terminal:**
```bash
mysql -u root -p < Database/papelaria.sql
```

O script recria o banco `papelaria` do zero e já insere os dados de teste. Depois, abra `Data/ConexaoMySQL.cs` e ajuste servidor, porta, usuário e senha do seu MySQL.

## Passo a passo para execução
```bash
dotnet run
```
Também é possível abrir a pasta no Visual Studio e executar com F5.

Logins de teste:

| Usuário | Senha | Perfil |
|---------|-------|--------|
| `admin` | `admin123` | ADMIN (acesso total) |
| `vendedor` | `vend123` | VENDEDOR (clientes, vendas e histórico) |

O perfil ESTOQUISTA acessa produtos, categorias, fornecedores e estoque. Crie um usuário desse perfil pela tela de usuários.

## Funcionalidades
- Login de usuário e controle de permissões por perfil
- CRUD de clientes, produtos, fornecedores, categorias e usuários
- Pesquisa de clientes e de produtos, com filtro de produtos por categoria
- Controle de estoque: posição atual, movimentação de entrada e saída e consulta de produtos com estoque baixo
- Registro de venda com cálculo automático do total, baixa automática no estoque e preço com desconto de promoção ativa
- Histórico e relatório de vendas por período, com exportação para CSV (abre no Excel)
- Tela principal com dashboard de indicadores

## Estrutura do projeto
```
PapelariaApp/
├── Data/       conexão com o MySQL
├── Model/      classes de domínio (Cliente, Produto, Venda, ...)
├── DAO/        acesso a dados, com SQL parametrizado e transações
├── View/       formulários Windows Forms
├── Util/       validação, tratamento de erros, segurança e sessão
├── Database/   script SQL completo
└── docs/       modelagens (MER e modelo físico) e screenshots
```

## Screenshots

### Login
![Login](docs\screenshots\login.jpeg)

### Tela principal
![Tela principal](docs\screenshots\principal.jpeg)

### Nova venda
![Nova venda](ddocs\screenshots\venda.jpeg)

### Controle de estoque
![Controle de estoque](docs\screenshots\estoque.jpeg)