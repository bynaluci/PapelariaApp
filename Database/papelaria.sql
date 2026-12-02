-- =====================================================================
-- Sistema Gerenciador de Papelaria
-- Script completo do banco de dados - MySQL 8.0.16+ (CHECK é aplicado)
-- Ordem: banco -> tabelas -> índices -> views -> massa de teste
-- =====================================================================

DROP DATABASE IF EXISTS papelaria;
CREATE DATABASE papelaria CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE papelaria;

-- ---------------------------------------------------------------------
-- 1. TABELAS BÁSICAS
-- ---------------------------------------------------------------------

CREATE TABLE usuarios (
    id_usuario     INT AUTO_INCREMENT,
    nome           VARCHAR(100) NOT NULL,
    login          VARCHAR(50)  NOT NULL,
    senha_hash     CHAR(64)     NOT NULL,  -- SHA-256 em hexadecimal minúsculo
    perfil         ENUM('ADMIN','VENDEDOR','ESTOQUISTA') NOT NULL DEFAULT 'VENDEDOR',
    ativo          TINYINT(1)   NOT NULL DEFAULT 1,
    data_cadastro  DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT pk_usuarios PRIMARY KEY (id_usuario),
    CONSTRAINT uq_usuarios_login UNIQUE (login)
) ENGINE=InnoDB;

CREATE TABLE clientes (
    id_cliente     INT AUTO_INCREMENT,
    nome           VARCHAR(100) NOT NULL,
    cpf            CHAR(11)     NOT NULL,  -- somente números
    email          VARCHAR(100),
    telefone       VARCHAR(20),
    endereco       VARCHAR(200),
    ativo          TINYINT(1)   NOT NULL DEFAULT 1,
    data_cadastro  DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT pk_clientes PRIMARY KEY (id_cliente),
    CONSTRAINT uq_clientes_cpf UNIQUE (cpf)
) ENGINE=InnoDB;

CREATE TABLE categorias (
    id_categoria   INT AUTO_INCREMENT,
    nome           VARCHAR(60)  NOT NULL,
    descricao      VARCHAR(200),
    CONSTRAINT pk_categorias PRIMARY KEY (id_categoria),
    CONSTRAINT uq_categorias_nome UNIQUE (nome)
) ENGINE=InnoDB;

CREATE TABLE fornecedores (
    id_fornecedor  INT AUTO_INCREMENT,
    razao_social   VARCHAR(120) NOT NULL,
    cnpj           CHAR(14)     NOT NULL,  -- somente números
    email          VARCHAR(100),
    telefone       VARCHAR(20),
    ativo          TINYINT(1)   NOT NULL DEFAULT 1,
    CONSTRAINT pk_fornecedores PRIMARY KEY (id_fornecedor),
    CONSTRAINT uq_fornecedores_cnpj UNIQUE (cnpj)
) ENGINE=InnoDB;

CREATE TABLE produtos (
    id_produto      INT AUTO_INCREMENT,
    nome            VARCHAR(120)  NOT NULL,
    codigo_barras   VARCHAR(20)   NOT NULL,
    id_categoria    INT           NOT NULL,
    preco_custo     DECIMAL(10,2) NOT NULL,
    preco_venda     DECIMAL(10,2) NOT NULL,
    estoque_minimo  INT           NOT NULL DEFAULT 5,
    ativo           TINYINT(1)    NOT NULL DEFAULT 1,
    CONSTRAINT pk_produtos PRIMARY KEY (id_produto),
    CONSTRAINT uq_produtos_codigo UNIQUE (codigo_barras),
    CONSTRAINT fk_produtos_categoria FOREIGN KEY (id_categoria)
        REFERENCES categorias (id_categoria),
    CONSTRAINT ck_produtos_custo  CHECK (preco_custo >= 0),
    CONSTRAINT ck_produtos_venda  CHECK (preco_venda > 0),
    CONSTRAINT ck_produtos_minimo CHECK (estoque_minimo >= 0)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 2. ESTOQUE (1:1 com produtos) E MOVIMENTAÇÕES
-- ---------------------------------------------------------------------

CREATE TABLE estoque (
    id_produto         INT      NOT NULL,
    quantidade_atual   INT      NOT NULL DEFAULT 0,
    data_atualizacao   DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
                                ON UPDATE CURRENT_TIMESTAMP,
    CONSTRAINT pk_estoque PRIMARY KEY (id_produto),
    CONSTRAINT fk_estoque_produto FOREIGN KEY (id_produto)
        REFERENCES produtos (id_produto) ON DELETE CASCADE,
    CONSTRAINT ck_estoque_qtd CHECK (quantidade_atual >= 0)
) ENGINE=InnoDB;

CREATE TABLE movimentacoes_estoque (
    id_movimentacao    INT AUTO_INCREMENT,
    id_produto         INT          NOT NULL,
    id_usuario         INT          NOT NULL,
    tipo               ENUM('ENTRADA','SAIDA') NOT NULL,
    quantidade         INT          NOT NULL,
    motivo             VARCHAR(100),
    data_movimentacao  DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT pk_movimentacoes PRIMARY KEY (id_movimentacao),
    CONSTRAINT fk_mov_produto FOREIGN KEY (id_produto) REFERENCES produtos (id_produto),
    CONSTRAINT fk_mov_usuario FOREIGN KEY (id_usuario) REFERENCES usuarios (id_usuario),
    CONSTRAINT ck_mov_qtd CHECK (quantidade > 0)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 3. VENDAS  (N:N Venda <-> Produto via itens_venda)
-- ---------------------------------------------------------------------

CREATE TABLE vendas (
    id_venda         INT AUTO_INCREMENT,
    id_cliente       INT NULL,                -- NULL = consumidor final
    id_usuario       INT NOT NULL,            -- vendedor que registrou
    data_venda       DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    valor_total      DECIMAL(10,2) NOT NULL DEFAULT 0,
    forma_pagamento  ENUM('DINHEIRO','CARTAO_DEBITO','CARTAO_CREDITO','PIX') NOT NULL,
    status           ENUM('CONCLUIDA','CANCELADA') NOT NULL DEFAULT 'CONCLUIDA',
    CONSTRAINT pk_vendas PRIMARY KEY (id_venda),
    CONSTRAINT fk_vendas_cliente FOREIGN KEY (id_cliente) REFERENCES clientes (id_cliente),
    CONSTRAINT fk_vendas_usuario FOREIGN KEY (id_usuario) REFERENCES usuarios (id_usuario),
    CONSTRAINT ck_vendas_total CHECK (valor_total >= 0)
) ENGINE=InnoDB;

CREATE TABLE itens_venda (
    id_venda        INT           NOT NULL,
    id_produto      INT           NOT NULL,
    quantidade      INT           NOT NULL,
    preco_unitario  DECIMAL(10,2) NOT NULL,  -- preço no momento da venda (histórico)
    subtotal        DECIMAL(10,2) NOT NULL,
    CONSTRAINT pk_itens_venda PRIMARY KEY (id_venda, id_produto),
    CONSTRAINT fk_itv_venda   FOREIGN KEY (id_venda)   REFERENCES vendas (id_venda)
        ON DELETE CASCADE,
    CONSTRAINT fk_itv_produto FOREIGN KEY (id_produto) REFERENCES produtos (id_produto),
    CONSTRAINT ck_itv_qtd   CHECK (quantidade > 0),
    CONSTRAINT ck_itv_preco CHECK (preco_unitario >= 0)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 4. COMPRAS  (N:N Pedido de Compra <-> Produto via itens_pedido_compra)
-- ---------------------------------------------------------------------

CREATE TABLE pedidos_compra (
    id_pedido_compra  INT AUTO_INCREMENT,
    id_fornecedor     INT NOT NULL,
    id_usuario        INT NOT NULL,
    data_pedido       DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    status            ENUM('ABERTO','RECEBIDO','CANCELADO') NOT NULL DEFAULT 'ABERTO',
    valor_total       DECIMAL(10,2) NOT NULL DEFAULT 0,
    CONSTRAINT pk_pedidos_compra PRIMARY KEY (id_pedido_compra),
    CONSTRAINT fk_pc_fornecedor FOREIGN KEY (id_fornecedor) REFERENCES fornecedores (id_fornecedor),
    CONSTRAINT fk_pc_usuario    FOREIGN KEY (id_usuario)    REFERENCES usuarios (id_usuario),
    CONSTRAINT ck_pc_total CHECK (valor_total >= 0)
) ENGINE=InnoDB;

CREATE TABLE itens_pedido_compra (
    id_pedido_compra  INT           NOT NULL,
    id_produto        INT           NOT NULL,
    quantidade        INT           NOT NULL,
    preco_unitario    DECIMAL(10,2) NOT NULL,
    CONSTRAINT pk_itens_pedido_compra PRIMARY KEY (id_pedido_compra, id_produto),
    CONSTRAINT fk_ipc_pedido  FOREIGN KEY (id_pedido_compra) REFERENCES pedidos_compra (id_pedido_compra)
        ON DELETE CASCADE,
    CONSTRAINT fk_ipc_produto FOREIGN KEY (id_produto) REFERENCES produtos (id_produto),
    CONSTRAINT ck_ipc_qtd   CHECK (quantidade > 0),
    CONSTRAINT ck_ipc_preco CHECK (preco_unitario >= 0)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 5. N:N Fornecedor <-> Produto
-- ---------------------------------------------------------------------

CREATE TABLE fornecedor_produto (
    id_fornecedor       INT           NOT NULL,
    id_produto          INT           NOT NULL,
    preco_fornecedor    DECIMAL(10,2) NOT NULL,
    prazo_entrega_dias  INT           NOT NULL DEFAULT 7,
    CONSTRAINT pk_fornecedor_produto PRIMARY KEY (id_fornecedor, id_produto),
    CONSTRAINT fk_fp_fornecedor FOREIGN KEY (id_fornecedor) REFERENCES fornecedores (id_fornecedor)
        ON DELETE CASCADE,
    CONSTRAINT fk_fp_produto    FOREIGN KEY (id_produto)    REFERENCES produtos (id_produto)
        ON DELETE CASCADE,
    CONSTRAINT ck_fp_preco CHECK (preco_fornecedor >= 0),
    CONSTRAINT ck_fp_prazo CHECK (prazo_entrega_dias >= 0)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 6. PROMOÇÕES  (N:N Promoção <-> Produto)
-- ---------------------------------------------------------------------

CREATE TABLE promocoes (
    id_promocao          INT AUTO_INCREMENT,
    nome                 VARCHAR(80)  NOT NULL,
    desconto_percentual  DECIMAL(5,2) NOT NULL,
    data_inicio          DATE         NOT NULL,
    data_fim             DATE         NOT NULL,
    ativa                TINYINT(1)   NOT NULL DEFAULT 1,
    CONSTRAINT pk_promocoes PRIMARY KEY (id_promocao),
    CONSTRAINT ck_promo_desc  CHECK (desconto_percentual > 0 AND desconto_percentual <= 100),
    CONSTRAINT ck_promo_datas CHECK (data_fim >= data_inicio)
) ENGINE=InnoDB;

CREATE TABLE promocao_produto (
    id_promocao  INT NOT NULL,
    id_produto   INT NOT NULL,
    CONSTRAINT pk_promocao_produto PRIMARY KEY (id_promocao, id_produto),
    CONSTRAINT fk_pp_promocao FOREIGN KEY (id_promocao) REFERENCES promocoes (id_promocao)
        ON DELETE CASCADE,
    CONSTRAINT fk_pp_produto  FOREIGN KEY (id_produto)  REFERENCES produtos (id_produto)
        ON DELETE CASCADE
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 7. ÍNDICES EXTRAS (pesquisas e relatórios)
-- ---------------------------------------------------------------------

CREATE INDEX idx_clientes_nome  ON clientes (nome);
CREATE INDEX idx_produtos_nome  ON produtos (nome);
CREATE INDEX idx_vendas_data    ON vendas (data_venda);

-- ---------------------------------------------------------------------
-- 8. VIEWS (consultas prontas para o C#)
-- ---------------------------------------------------------------------

-- Produtos com estoque baixo (quantidade <= mínimo)
CREATE VIEW vw_estoque_baixo AS
SELECT p.id_produto,
       p.nome,
       c.nome AS categoria,
       e.quantidade_atual,
       p.estoque_minimo
FROM produtos p
JOIN categorias c ON c.id_categoria = p.id_categoria
JOIN estoque    e ON e.id_produto   = p.id_produto
WHERE p.ativo = 1
  AND e.quantidade_atual <= p.estoque_minimo;

-- Histórico / relatório de vendas
CREATE VIEW vw_historico_vendas AS
SELECT v.id_venda,
       v.data_venda,
       COALESCE(c.nome, 'Consumidor final') AS cliente,
       u.nome AS vendedor,
       v.forma_pagamento,
       v.status,
       v.valor_total
FROM vendas v
LEFT JOIN clientes c ON c.id_cliente = v.id_cliente
JOIN usuarios u      ON u.id_usuario = v.id_usuario;

-- =====================================================================
-- MASSA DE TESTE
-- Logins: admin / admin123   e   vendedor / vend123
-- =====================================================================

INSERT INTO usuarios (nome, login, senha_hash, perfil) VALUES
('Administrador', 'admin',    SHA2('admin123', 256), 'ADMIN'),
('Maria Vendedora', 'vendedor', SHA2('vend123', 256), 'VENDEDOR');

INSERT INTO categorias (nome, descricao) VALUES
('Material Escolar',      'Canetas, lápis, borrachas e afins'),
('Material de Escritório','Papel, grampeadores e organização'),
('Informática',           'Periféricos e acessórios'),
('Livros e Cadernos',     'Livros e cadernos em geral'),
('Impressão',             'Impressoras e cartuchos');

INSERT INTO fornecedores (razao_social, cnpj, email, telefone) VALUES
('Distribuidora Papel & Cia Ltda', '11222333000181', 'vendas@papelecia.com.br', '(11) 3000-1111'),
('Escritório Total S.A.',          '22333444000172', 'contato@escritoriototal.com.br', '(11) 3000-2222'),
('Tech Suprimentos Ltda',          '33444555000163', 'comercial@techsuprimentos.com.br', '(11) 3000-3333');

INSERT INTO clientes (nome, cpf, email, telefone, endereco) VALUES
('Ana Souza',    '11111111111', 'ana@email.com',    '(11) 90000-0001', 'Rua das Flores, 100'),
('Bruno Lima',   '22222222222', 'bruno@email.com',  '(11) 90000-0002', 'Av. Central, 250'),
('Carla Mendes', '33333333333', 'carla@email.com',  '(11) 90000-0003', 'Rua do Comércio, 75');

INSERT INTO produtos (nome, codigo_barras, id_categoria, preco_custo, preco_venda, estoque_minimo) VALUES
('Caderno 10 matérias',          '7890000000001', 4,  12.00,  22.90, 10),
('Caneta esferográfica azul',    '7890000000002', 1,   0.80,   2.50, 30),
('Lápis preto HB',               '7890000000003', 1,   0.50,   1.80, 30),
('Resma papel A4 500 folhas',    '7890000000004', 2,  18.00,  29.90, 10),
('Grampeador médio',             '7890000000005', 2,   9.00,  19.90,  5),
('Pen drive 64GB',               '7890000000006', 3,  25.00,  44.90,  5),
('Mouse óptico USB',             '7890000000007', 3,  15.00,  29.90,  5),
('Impressora jato de tinta',     '7890000000008', 5, 280.00, 429.90,  2),
('Cartucho de tinta preto',      '7890000000009', 5,  45.00,  79.90,  5),
('Livro Dom Casmurro',           '7890000000010', 4,  18.00,  34.90,  3);

-- Estoque inicial (mouse e cartucho já ficam abaixo do mínimo, para demonstrar a consulta)
INSERT INTO estoque (id_produto, quantidade_atual) VALUES
(1, 40), (2, 200), (3, 150), (4, 50), (5, 15),
(6, 20), (7, 4),   (8, 6),   (9, 3),  (10, 12);

-- Entradas correspondentes ao estoque inicial
INSERT INTO movimentacoes_estoque (id_produto, id_usuario, tipo, quantidade, motivo)
SELECT id_produto, 1, 'ENTRADA', quantidade_atual, 'Estoque inicial'
FROM estoque;

-- Fornecedor <-> Produto (N:N)
INSERT INTO fornecedor_produto (id_fornecedor, id_produto, preco_fornecedor, prazo_entrega_dias) VALUES
(1, 1, 11.50, 5), (1, 2, 0.75, 5), (1, 3, 0.45, 5), (1, 10, 17.00, 10),
(2, 4, 17.50, 3), (2, 5, 8.50, 3), (2, 9, 46.00, 7),
(3, 6, 24.00, 7), (3, 7, 14.00, 7), (3, 8, 275.00, 15), (3, 9, 44.00, 7);

-- Promoções <-> Produto (N:N)
INSERT INTO promocoes (nome, desconto_percentual, data_inicio, data_fim) VALUES
('Volta às Aulas',        10.00, '2027-01-15', '2027-02-15'),
('Semana da Informática', 15.00, '2026-12-01', '2026-12-07');

INSERT INTO promocao_produto (id_promocao, id_produto) VALUES
(1, 1), (1, 2), (1, 3),
(2, 6), (2, 7);

-- Pedido de compra em aberto (N:N Pedido <-> Produto)
INSERT INTO pedidos_compra (id_fornecedor, id_usuario, status, valor_total)
VALUES (3, 1, 'ABERTO', 750.00);

INSERT INTO itens_pedido_compra (id_pedido_compra, id_produto, quantidade, preco_unitario) VALUES
(1, 7, 20, 15.00),
(1, 9, 10, 45.00);

-- Venda de exemplo, feita em transação (mesmo padrão que o C# deve seguir):
-- grava venda + itens, baixa o estoque e registra a saída
START TRANSACTION;

INSERT INTO vendas (id_cliente, id_usuario, forma_pagamento, valor_total)
VALUES (1, 2, 'PIX', 103.20);

INSERT INTO itens_venda (id_venda, id_produto, quantidade, preco_unitario, subtotal) VALUES
(1, 1, 2, 22.90, 45.80),
(1, 2, 5,  2.50, 12.50),
(1, 6, 1, 44.90, 44.90);

UPDATE estoque SET quantidade_atual = quantidade_atual - 2 WHERE id_produto = 1;
UPDATE estoque SET quantidade_atual = quantidade_atual - 5 WHERE id_produto = 2;
UPDATE estoque SET quantidade_atual = quantidade_atual - 1 WHERE id_produto = 6;

INSERT INTO movimentacoes_estoque (id_produto, id_usuario, tipo, quantidade, motivo) VALUES
(1, 2, 'SAIDA', 2, 'Venda #1'),
(2, 2, 'SAIDA', 5, 'Venda #1'),
(6, 2, 'SAIDA', 1, 'Venda #1');

COMMIT;

-- Consultas de conferência:
-- SELECT * FROM vw_estoque_baixo;
-- SELECT * FROM vw_historico_vendas;
