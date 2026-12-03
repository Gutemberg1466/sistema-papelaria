-- =====================================================================
-- Sistema de Papelaria - Script de criação do banco (MySQL 8+)
-- Atividade Final - Programação Visual
-- Execução: mysql -u root -p < 01_schema.sql
-- =====================================================================

SET NAMES utf8mb4;
DROP DATABASE IF EXISTS papelaria;
CREATE DATABASE papelaria
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;
SET NAMES utf8mb4;   -- garante UTF-8 mesmo se o cliente mysql usar outra codificação
USE papelaria;

-- ---------------------------------------------------------------------
-- 1. USUARIOS (login e perfis de acesso)
-- Senha armazenada como SHA-256 hex de (salt + senha). Nunca em texto puro.
-- ---------------------------------------------------------------------
CREATE TABLE usuarios (
    id            INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    nome          VARCHAR(100) NOT NULL,
    login         VARCHAR(40)  NOT NULL,
    salt          CHAR(16)     NOT NULL,
    senha_hash    CHAR(64)     NOT NULL,
    perfil        ENUM('ADMIN','VENDEDOR','ESTOQUISTA') NOT NULL DEFAULT 'VENDEDOR',
    ativo         TINYINT(1)   NOT NULL DEFAULT 1,
    criado_em     DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT uq_usuarios_login UNIQUE (login)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 2. CLIENTES
-- ---------------------------------------------------------------------
CREATE TABLE clientes (
    id            INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    nome          VARCHAR(120) NOT NULL,
    cpf           CHAR(11)     NULL,
    email         VARCHAR(120) NULL,
    telefone      VARCHAR(20)  NULL,
    endereco      VARCHAR(200) NULL,
    ativo         TINYINT(1)   NOT NULL DEFAULT 1,
    criado_em     DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT uq_clientes_cpf UNIQUE (cpf)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 3. CATEGORIAS
-- ---------------------------------------------------------------------
CREATE TABLE categorias (
    id            INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    nome          VARCHAR(60)  NOT NULL,
    descricao     VARCHAR(200) NULL,
    CONSTRAINT uq_categorias_nome UNIQUE (nome)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 4. FORNECEDORES
-- ---------------------------------------------------------------------
CREATE TABLE fornecedores (
    id            INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    razao_social  VARCHAR(120) NOT NULL,
    cnpj          CHAR(14)     NULL,
    email         VARCHAR(120) NULL,
    telefone      VARCHAR(20)  NULL,
    endereco      VARCHAR(200) NULL,
    ativo         TINYINT(1)   NOT NULL DEFAULT 1,
    CONSTRAINT uq_fornecedores_cnpj UNIQUE (cnpj)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 5. PRODUTOS (N:1 com categorias)
-- ---------------------------------------------------------------------
CREATE TABLE produtos (
    id              INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    codigo          VARCHAR(30)   NOT NULL,
    nome            VARCHAR(120)  NOT NULL,
    descricao       VARCHAR(250)  NULL,
    categoria_id    INT UNSIGNED  NOT NULL,
    preco_custo     DECIMAL(10,2) NOT NULL DEFAULT 0,
    preco_venda     DECIMAL(10,2) NOT NULL,
    ativo           TINYINT(1)    NOT NULL DEFAULT 1,
    CONSTRAINT uq_produtos_codigo UNIQUE (codigo),
    CONSTRAINT fk_produtos_categoria FOREIGN KEY (categoria_id)
        REFERENCES categorias (id) ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT ck_produtos_precos CHECK (preco_custo >= 0 AND preco_venda >= 0),
    INDEX ix_produtos_nome (nome),
    INDEX ix_produtos_categoria (categoria_id)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 6. ESTOQUE (1:1 com produtos) - saldo atual
-- ---------------------------------------------------------------------
CREATE TABLE estoque (
    produto_id      INT UNSIGNED  PRIMARY KEY,
    quantidade      INT           NOT NULL DEFAULT 0,
    estoque_minimo  INT           NOT NULL DEFAULT 5,
    atualizado_em   DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP
                                  ON UPDATE CURRENT_TIMESTAMP,
    CONSTRAINT fk_estoque_produto FOREIGN KEY (produto_id)
        REFERENCES produtos (id) ON UPDATE CASCADE ON DELETE CASCADE,
    CONSTRAINT ck_estoque_qtd CHECK (quantidade >= 0 AND estoque_minimo >= 0)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 7. MOVIMENTACOES_ESTOQUE (histórico de entradas e saídas)
-- ---------------------------------------------------------------------
CREATE TABLE movimentacoes_estoque (
    id            BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    produto_id    INT UNSIGNED NOT NULL,
    usuario_id    INT UNSIGNED NULL,
    tipo          ENUM('ENTRADA','SAIDA') NOT NULL,
    quantidade    INT          NOT NULL,
    motivo        VARCHAR(120) NULL,
    data_mov      DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_mov_produto FOREIGN KEY (produto_id)
        REFERENCES produtos (id) ON UPDATE CASCADE ON DELETE CASCADE,
    CONSTRAINT fk_mov_usuario FOREIGN KEY (usuario_id)
        REFERENCES usuarios (id) ON UPDATE CASCADE ON DELETE SET NULL,
    CONSTRAINT ck_mov_qtd CHECK (quantidade > 0),
    INDEX ix_mov_produto_data (produto_id, data_mov)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 8. VENDAS (cabeçalho)
-- ---------------------------------------------------------------------
CREATE TABLE vendas (
    id              INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    cliente_id      INT UNSIGNED  NULL,           -- NULL = consumidor final
    usuario_id      INT UNSIGNED  NOT NULL,
    data_venda      DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    forma_pagamento ENUM('DINHEIRO','CARTAO_DEBITO','CARTAO_CREDITO','PIX') NOT NULL,
    valor_total     DECIMAL(12,2) NOT NULL DEFAULT 0,
    CONSTRAINT fk_vendas_cliente FOREIGN KEY (cliente_id)
        REFERENCES clientes (id) ON UPDATE CASCADE ON DELETE SET NULL,
    CONSTRAINT fk_vendas_usuario FOREIGN KEY (usuario_id)
        REFERENCES usuarios (id) ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT ck_vendas_total CHECK (valor_total >= 0),
    INDEX ix_vendas_data (data_venda)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 9. ITENS_VENDA  -> relacionamento N:N  vendas <-> produtos
-- ---------------------------------------------------------------------
CREATE TABLE itens_venda (
    venda_id        INT UNSIGNED  NOT NULL,
    produto_id      INT UNSIGNED  NOT NULL,
    quantidade      INT           NOT NULL,
    preco_unitario  DECIMAL(10,2) NOT NULL,
    desconto        DECIMAL(10,2) NOT NULL DEFAULT 0,
    subtotal        DECIMAL(12,2) AS (quantidade * preco_unitario - desconto) STORED,
    PRIMARY KEY (venda_id, produto_id),
    CONSTRAINT fk_iv_venda FOREIGN KEY (venda_id)
        REFERENCES vendas (id) ON UPDATE CASCADE ON DELETE CASCADE,
    CONSTRAINT fk_iv_produto FOREIGN KEY (produto_id)
        REFERENCES produtos (id) ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT ck_iv_valores CHECK (quantidade > 0 AND preco_unitario >= 0 AND desconto >= 0)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 10. PEDIDOS_COMPRA (cabeçalho de compra de reposição)
-- ---------------------------------------------------------------------
CREATE TABLE pedidos_compra (
    id              INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    fornecedor_id   INT UNSIGNED  NOT NULL,
    usuario_id      INT UNSIGNED  NOT NULL,
    data_pedido     DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    status          ENUM('ABERTO','RECEBIDO','CANCELADO') NOT NULL DEFAULT 'ABERTO',
    valor_total     DECIMAL(12,2) NOT NULL DEFAULT 0,
    CONSTRAINT fk_pc_fornecedor FOREIGN KEY (fornecedor_id)
        REFERENCES fornecedores (id) ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT fk_pc_usuario FOREIGN KEY (usuario_id)
        REFERENCES usuarios (id) ON UPDATE CASCADE ON DELETE RESTRICT
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 11. ITENS_PEDIDO_COMPRA -> N:N pedidos_compra <-> produtos
-- ---------------------------------------------------------------------
CREATE TABLE itens_pedido_compra (
    pedido_id       INT UNSIGNED  NOT NULL,
    produto_id      INT UNSIGNED  NOT NULL,
    quantidade      INT           NOT NULL,
    preco_custo     DECIMAL(10,2) NOT NULL,
    PRIMARY KEY (pedido_id, produto_id),
    CONSTRAINT fk_ipc_pedido FOREIGN KEY (pedido_id)
        REFERENCES pedidos_compra (id) ON UPDATE CASCADE ON DELETE CASCADE,
    CONSTRAINT fk_ipc_produto FOREIGN KEY (produto_id)
        REFERENCES produtos (id) ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT ck_ipc_valores CHECK (quantidade > 0 AND preco_custo >= 0)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 12. PRODUTO_FORNECEDOR -> N:N produtos <-> fornecedores
-- ---------------------------------------------------------------------
CREATE TABLE produto_fornecedor (
    produto_id      INT UNSIGNED  NOT NULL,
    fornecedor_id   INT UNSIGNED  NOT NULL,
    preco_fornecedor DECIMAL(10,2) NULL,
    PRIMARY KEY (produto_id, fornecedor_id),
    CONSTRAINT fk_pf_produto FOREIGN KEY (produto_id)
        REFERENCES produtos (id) ON UPDATE CASCADE ON DELETE CASCADE,
    CONSTRAINT fk_pf_fornecedor FOREIGN KEY (fornecedor_id)
        REFERENCES fornecedores (id) ON UPDATE CASCADE ON DELETE CASCADE
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 13. PROMOCOES
-- ---------------------------------------------------------------------
CREATE TABLE promocoes (
    id                  INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    nome                VARCHAR(80)   NOT NULL,
    percentual_desconto DECIMAL(5,2)  NOT NULL,
    data_inicio         DATE          NOT NULL,
    data_fim            DATE          NOT NULL,
    ativa               TINYINT(1)    NOT NULL DEFAULT 1,
    CONSTRAINT ck_promo_pct CHECK (percentual_desconto > 0 AND percentual_desconto <= 100),
    CONSTRAINT ck_promo_datas CHECK (data_fim >= data_inicio)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 14. PROMOCAO_PRODUTO -> N:N promocoes <-> produtos
-- ---------------------------------------------------------------------
CREATE TABLE promocao_produto (
    promocao_id     INT UNSIGNED NOT NULL,
    produto_id      INT UNSIGNED NOT NULL,
    PRIMARY KEY (promocao_id, produto_id),
    CONSTRAINT fk_pp_promocao FOREIGN KEY (promocao_id)
        REFERENCES promocoes (id) ON UPDATE CASCADE ON DELETE CASCADE,
    CONSTRAINT fk_pp_produto FOREIGN KEY (produto_id)
        REFERENCES produtos (id) ON UPDATE CASCADE ON DELETE CASCADE
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- VIEWS de apoio a consultas e relatórios
-- ---------------------------------------------------------------------
CREATE OR REPLACE VIEW vw_estoque_baixo AS
SELECT p.id, p.codigo, p.nome, c.nome AS categoria,
       e.quantidade, e.estoque_minimo
FROM produtos p
JOIN categorias c ON c.id = p.categoria_id
JOIN estoque e    ON e.produto_id = p.id
WHERE p.ativo = 1 AND e.quantidade <= e.estoque_minimo;

CREATE OR REPLACE VIEW vw_vendas_resumo AS
SELECT v.id, v.data_venda, COALESCE(c.nome, 'Consumidor final') AS cliente,
       u.nome AS vendedor, v.forma_pagamento, v.valor_total,
       (SELECT COALESCE(SUM(iv.quantidade),0) FROM itens_venda iv WHERE iv.venda_id = v.id) AS qtd_itens
FROM vendas v
LEFT JOIN clientes c ON c.id = v.cliente_id
JOIN usuarios u      ON u.id = v.usuario_id;
