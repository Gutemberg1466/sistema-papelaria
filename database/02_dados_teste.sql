-- =====================================================================
-- Massa de teste para demonstração - Sistema de Papelaria
-- Execute DEPOIS do 01_schema.sql
-- Usuários de teste:  admin/admin123 | vendedor/vend123 | estoque/estq123
-- =====================================================================
SET NAMES utf8mb4;   -- garante UTF-8 mesmo se o cliente mysql usar outra codificação
USE papelaria;

INSERT INTO usuarios (nome, login, salt, senha_hash, perfil) VALUES
('Administrador',        'admin',    'a1b2c3d4e5f60718', SHA2(CONCAT('a1b2c3d4e5f60718','admin123'),256), 'ADMIN'),
('Maria Vendedora',      'vendedor', '0f9e8d7c6b5a4938', SHA2(CONCAT('0f9e8d7c6b5a4938','vend123'),256),  'VENDEDOR'),
('Carlos Estoquista',    'estoque',  '1122334455667788', SHA2(CONCAT('1122334455667788','estq123'),256),  'ESTOQUISTA');

INSERT INTO categorias (nome, descricao) VALUES
('Cadernos e Papéis',  'Cadernos, blocos, folhas e papéis'),
('Canetas e Lápis',    'Escrita: canetas, lápis, marca-texto'),
('Material Escolar',   'Mochilas, estojos, réguas, colas'),
('Escritório',         'Grampeadores, pastas, clipes, post-it'),
('Informática',        'Pen drives, mouses, cabos, mídias'),
('Impressão',          'Impressoras, cartuchos e toners'),
('Livros',             'Livros didáticos e literatura');

INSERT INTO fornecedores (razao_social, cnpj, email, telefone, endereco) VALUES
('Papéis Brasil Distribuidora Ltda', '11222333000181', 'vendas@papeisbrasil.com.br', '(11) 3000-1001', 'Av. Industrial, 100 - São Paulo/SP'),
('Escrita Total Comércio S.A.',      '22333444000172', 'contato@escritatotal.com.br', '(11) 3000-1002', 'Rua das Canetas, 25 - Osasco/SP'),
('InfoTech Suprimentos Ltda',        '33444555000163', 'comercial@infotech.com.br',   '(11) 3000-1003', 'Rua da Tecnologia, 500 - Barueri/SP'),
('Tinta & Toner Express ME',         '44555666000154', 'pedidos@tintatoner.com.br',   '(11) 3000-1004', 'Av. dos Cartuchos, 78 - Guarulhos/SP'),
('Editora Saber Livros Ltda',        '55666777000145', 'atacado@editorasaber.com.br', '(11) 3000-1005', 'Rua dos Livros, 12 - São Paulo/SP');

INSERT INTO clientes (nome, cpf, email, telefone, endereco) VALUES
('Ana Paula Souza',     '12345678901', 'ana.souza@email.com',    '(11) 98888-0001', 'Rua A, 10 - Osasco/SP'),
('Bruno Lima',          '23456789012', 'bruno.lima@email.com',   '(11) 98888-0002', 'Rua B, 20 - Osasco/SP'),
('Camila Ferreira',     '34567890123', 'camila.f@email.com',     '(11) 98888-0003', 'Rua C, 30 - Carapicuíba/SP'),
('Diego Martins',       '45678901234', 'diego.m@email.com',      '(11) 98888-0004', 'Rua D, 40 - Barueri/SP'),
('Escola Aprender Mais', NULL,         'compras@aprendermais.edu.br', '(11) 3555-0005', 'Av. Escolar, 500 - Osasco/SP'),
('Fernanda Costa',      '56789012345', 'fernanda.c@email.com',   '(11) 98888-0006', 'Rua F, 60 - São Paulo/SP'),
('Gustavo Alves',       '67890123456', 'gustavo.a@email.com',    '(11) 98888-0007', 'Rua G, 70 - Osasco/SP'),
('Helena Rocha',        '78901234567', 'helena.r@email.com',     '(11) 98888-0008', 'Rua H, 80 - Osasco/SP');

-- categoria_id: 1 Cadernos, 2 Canetas, 3 Escolar, 4 Escritório, 5 Informática, 6 Impressão, 7 Livros
INSERT INTO produtos (codigo, nome, descricao, categoria_id, preco_custo, preco_venda) VALUES
('CAD-001', 'Caderno Universitário 10 matérias',  'Capa dura, 200 folhas',        1, 14.00, 24.90),
('CAD-002', 'Caderno Brochura 96 folhas',         'Capa flexível',                1,  5.50, 11.90),
('CAD-003', 'Bloco de Notas A5',                  'Pautado, 50 folhas',           1,  3.00,  7.50),
('CAD-004', 'Papel Sulfite A4 500 folhas',        'Resma 75g',                    1, 18.00, 29.90),
('CAN-001', 'Caneta Esferográfica Azul',          'Ponta 1.0mm',                  2,  0.80,  2.50),
('CAN-002', 'Caneta Esferográfica Preta',         'Ponta 1.0mm',                  2,  0.80,  2.50),
('CAN-003', 'Lápis Preto HB',                     'Caixa com 1 unidade',          2,  0.50,  1.80),
('CAN-004', 'Marca-texto Amarelo',                'Ponta chanfrada',              2,  2.00,  5.90),
('CAN-005', 'Kit Canetas Coloridas 12 cores',     'Hidrográficas',                2,  9.00, 19.90),
('ESC-001', 'Mochila Escolar Média',              'Poliéster reforçado',          3, 48.00, 99.90),
('ESC-002', 'Estojo Duplo',                       'Dois compartimentos',          3,  8.00, 21.90),
('ESC-003', 'Régua 30 cm',                        'Acrílico transparente',        3,  1.20,  3.90),
('ESC-004', 'Cola Branca 90g',                    'Lavável',                      3,  2.00,  5.50),
('ESC-005', 'Tesoura Escolar',                    'Ponta redonda',                3,  3.50,  8.90),
('OFI-001', 'Grampeador Médio',                   'Capacidade 25 folhas',         4, 12.00, 26.90),
('OFI-002', 'Caixa de Clipes 100 un',             'Aço galvanizado',              4,  1.50,  4.50),
('OFI-003', 'Pasta Suspensa',                     'Com visor',                    4,  1.80,  4.90),
('OFI-004', 'Post-it 76x76 100 folhas',           'Amarelo',                      4,  4.00,  9.90),
('INF-001', 'Pen Drive 32GB',                     'USB 3.0',                      5, 22.00, 44.90),
('INF-002', 'Mouse USB Óptico',                   'Com fio',                      5, 12.00, 29.90),
('INF-003', 'Cabo HDMI 2m',                       'Alta velocidade',              5, 10.00, 24.90),
('INF-004', 'Mouse Pad',                          'Tecido antiderrapante',        5,  5.00, 14.90),
('IMP-001', 'Impressora Jato de Tinta Multifuncional', 'Wi-Fi, colorida',          6, 380.00, 649.00),
('IMP-002', 'Cartucho Preto 664',                 'Compatível HP',                6, 35.00, 69.90),
('IMP-003', 'Cartucho Colorido 664',              'Compatível HP',                6, 40.00, 79.90),
('IMP-004', 'Toner Laser Preto',                  'Rendimento 1500 págs',         6, 70.00, 139.90),
('LIV-001', 'Dicionário Escolar Português',       'Edição atualizada',            7, 22.00, 49.90),
('LIV-002', 'Atlas Geográfico Escolar',           'Ilustrado',                    7, 28.00, 59.90),
('LIV-003', 'Livro de Matemática 9º ano',         'Didático',                     7, 40.00, 84.90),
('LIV-004', 'Dom Casmurro',                       'Literatura brasileira',        7, 12.00, 29.90);

-- Estoque inicial (antes das vendas de teste abaixo)
INSERT INTO estoque (produto_id, quantidade, estoque_minimo)
SELECT id,
       CASE
         WHEN codigo LIKE 'CAN-%' THEN 200
         WHEN codigo IN ('IMP-001') THEN 6
         WHEN codigo LIKE 'IMP-%' THEN 12
         WHEN codigo LIKE 'LIV-%' THEN 15
         ELSE 40
       END,
       CASE
         WHEN codigo LIKE 'CAN-%' THEN 50
         WHEN codigo = 'IMP-001' THEN 2
         WHEN codigo LIKE 'IMP-%' THEN 5
         ELSE 10
       END
FROM produtos;

INSERT INTO movimentacoes_estoque (produto_id, usuario_id, tipo, quantidade, motivo, data_mov)
SELECT e.produto_id, 3, 'ENTRADA', e.quantidade, 'Estoque inicial', '2026-11-01 08:00:00'
FROM estoque e;

-- Produtos x Fornecedores (N:N)
INSERT INTO produto_fornecedor (produto_id, fornecedor_id, preco_fornecedor)
SELECT p.id,
       CASE p.categoria_id
         WHEN 1 THEN 1 WHEN 2 THEN 2 WHEN 3 THEN 2 WHEN 4 THEN 1
         WHEN 5 THEN 3 WHEN 6 THEN 4 WHEN 7 THEN 5 END,
       p.preco_custo
FROM produtos p;
-- alguns produtos com segundo fornecedor
INSERT INTO produto_fornecedor (produto_id, fornecedor_id, preco_fornecedor)
SELECT id, 1, preco_custo * 1.05 FROM produtos WHERE codigo IN ('CAN-001','CAN-002','ESC-004');
INSERT INTO produto_fornecedor (produto_id, fornecedor_id, preco_fornecedor)
SELECT id, 3, preco_custo * 0.97 FROM produtos WHERE codigo IN ('IMP-002','IMP-003');

-- Promoções (N:N com produtos)
INSERT INTO promocoes (nome, percentual_desconto, data_inicio, data_fim, ativa) VALUES
('Volta às Aulas',      15.00, '2026-01-15', '2026-02-28', 1),
('Semana da Informática', 10.00, '2026-11-20', '2026-12-31', 1),
('Queima de Cartuchos',  20.00, '2026-11-25', '2026-12-15', 1);

INSERT INTO promocao_produto (promocao_id, produto_id)
SELECT 1, id FROM produtos WHERE categoria_id IN (1,3);
INSERT INTO promocao_produto (promocao_id, produto_id)
SELECT 2, id FROM produtos WHERE categoria_id = 5;
INSERT INTO promocao_produto (promocao_id, produto_id)
SELECT 3, id FROM produtos WHERE codigo IN ('IMP-002','IMP-003');

-- Pedidos de compra de exemplo
INSERT INTO pedidos_compra (fornecedor_id, usuario_id, data_pedido, status) VALUES
(1, 1, '2026-11-10 10:00:00', 'RECEBIDO'),
(4, 1, '2026-11-18 14:30:00', 'ABERTO'),
(3, 3, '2026-11-22 09:15:00', 'ABERTO');

INSERT INTO itens_pedido_compra (pedido_id, produto_id, quantidade, preco_custo)
SELECT 1, id, 30, preco_custo FROM produtos WHERE codigo IN ('CAD-001','CAD-004','OFI-002');
INSERT INTO itens_pedido_compra (pedido_id, produto_id, quantidade, preco_custo)
SELECT 2, id, 20, preco_custo FROM produtos WHERE codigo IN ('IMP-002','IMP-003','IMP-004');
INSERT INTO itens_pedido_compra (pedido_id, produto_id, quantidade, preco_custo)
SELECT 3, id, 15, preco_custo FROM produtos WHERE codigo IN ('INF-001','INF-002');

UPDATE pedidos_compra pc
SET valor_total = (SELECT COALESCE(SUM(quantidade * preco_custo),0)
                   FROM itens_pedido_compra WHERE pedido_id = pc.id);

-- Vendas de exemplo
INSERT INTO vendas (cliente_id, usuario_id, data_venda, forma_pagamento) VALUES
(1,    2, '2026-11-20 10:15:00', 'PIX'),
(2,    2, '2026-11-21 14:40:00', 'CARTAO_CREDITO'),
(NULL, 2, '2026-11-22 09:05:00', 'DINHEIRO'),
(5,    1, '2026-11-24 16:20:00', 'CARTAO_DEBITO'),
(3,    2, '2026-11-26 11:00:00', 'PIX'),
(4,    2, '2026-11-28 15:45:00', 'CARTAO_CREDITO'),
(NULL, 2, '2026-12-01 10:30:00', 'DINHEIRO'),
(6,    2, '2026-12-01 17:10:00', 'PIX');

INSERT INTO itens_venda (venda_id, produto_id, quantidade, preco_unitario, desconto)
SELECT 1, id, 2, preco_venda, 0 FROM produtos WHERE codigo IN ('CAD-001','CAN-001');
INSERT INTO itens_venda (venda_id, produto_id, quantidade, preco_unitario, desconto)
SELECT 2, id, 1, preco_venda, 0 FROM produtos WHERE codigo IN ('INF-001','INF-002','INF-004');
INSERT INTO itens_venda (venda_id, produto_id, quantidade, preco_unitario, desconto)
SELECT 3, id, 5, preco_venda, 0 FROM produtos WHERE codigo IN ('CAN-002','CAN-003');
INSERT INTO itens_venda (venda_id, produto_id, quantidade, preco_unitario, desconto)
SELECT 4, id, 10, preco_venda, preco_venda FROM produtos WHERE codigo IN ('CAD-002','ESC-002');
INSERT INTO itens_venda (venda_id, produto_id, quantidade, preco_unitario, desconto)
SELECT 5, id, 1, preco_venda, 0 FROM produtos WHERE codigo IN ('IMP-002','IMP-003');
INSERT INTO itens_venda (venda_id, produto_id, quantidade, preco_unitario, desconto)
SELECT 6, id, 1, preco_venda, 0 FROM produtos WHERE codigo IN ('IMP-001');
INSERT INTO itens_venda (venda_id, produto_id, quantidade, preco_unitario, desconto)
SELECT 7, id, 3, preco_venda, 0 FROM produtos WHERE codigo IN ('CAN-001','CAN-004','ESC-003');
INSERT INTO itens_venda (venda_id, produto_id, quantidade, preco_unitario, desconto)
SELECT 8, id, 1, preco_venda, 0 FROM produtos WHERE codigo IN ('LIV-001','LIV-003','OFI-004');

UPDATE vendas v
SET valor_total = (SELECT COALESCE(SUM(subtotal),0) FROM itens_venda WHERE venda_id = v.id);

-- Baixa de estoque correspondente às vendas de teste + histórico de saídas
INSERT INTO movimentacoes_estoque (produto_id, usuario_id, tipo, quantidade, motivo, data_mov)
SELECT iv.produto_id, v.usuario_id, 'SAIDA', iv.quantidade,
       CONCAT('Venda #', v.id), v.data_venda
FROM itens_venda iv JOIN vendas v ON v.id = iv.venda_id;

UPDATE estoque e
SET e.quantidade = e.quantidade - COALESCE(
    (SELECT SUM(iv.quantidade) FROM itens_venda iv WHERE iv.produto_id = e.produto_id), 0);

-- Deixa alguns produtos em estoque baixo para demonstrar o alerta
UPDATE estoque SET quantidade = 3 WHERE produto_id IN (SELECT id FROM produtos WHERE codigo IN ('IMP-004','ESC-001'));
UPDATE estoque SET quantidade = 8 WHERE produto_id IN (SELECT id FROM produtos WHERE codigo IN ('LIV-004'));
