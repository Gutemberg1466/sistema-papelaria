#!/usr/bin/env python3
"""Monta docs/Modelagem_Papelaria.pdf (MER + modelo físico + dicionário de dados + decisões)."""
import json, os
from reportlab.lib.pagesizes import A4, landscape
from reportlab.lib import colors
from reportlab.lib.styles import getSampleStyleSheet, ParagraphStyle
from reportlab.platypus import (BaseDocTemplate, PageTemplate, Frame, Paragraph, Spacer, Image, PageBreak, KeepTogether,
                                Table, TableStyle, NextPageTemplate)
from reportlab.pdfbase import pdfmetrics
from reportlab.pdfbase.ttfonts import TTFont
from PIL import Image as PI

D = os.path.dirname(os.path.abspath(__file__)); IMG = os.path.join(D, "img")
pdfmetrics.registerFont(TTFont("DJ", "/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf"))
pdfmetrics.registerFont(TTFont("DJB", "/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf"))
ss = getSampleStyleSheet()
H1 = ParagraphStyle("H1", fontName="DJB", fontSize=16, textColor=colors.HexColor("#1F4E79"), spaceAfter=8)
H2 = ParagraphStyle("H2", fontName="DJB", fontSize=11.5, textColor=colors.HexColor("#1F4E79"), spaceBefore=8, spaceAfter=4)
B = ParagraphStyle("B", fontName="DJ", fontSize=9.5, leading=13.5, spaceAfter=3)
SM = ParagraphStyle("SM", fontName="DJ", fontSize=8, leading=10)

def foot(c, doc):
    c.saveState(); c.setFont("DJ", 8); c.setFillColor(colors.grey)
    c.drawString(30, 18, "Sistema de Papelaria — Modelagem de dados"); c.drawRightString(doc.pagesize[0]-30, 18, f"Pág. {doc.page}")
    c.restoreState()

doc = BaseDocTemplate(os.path.join(D, "Modelagem_Papelaria.pdf"), pagesize=landscape(A4), title="Modelagem - Sistema de Papelaria")
W, H = landscape(A4)
fr = Frame(30, 30, W-60, H-60, id="f")
doc.addPageTemplates([PageTemplate(id="L", frames=[fr], onPage=foot, pagesize=landscape(A4))])

def img(name, maxw=W-60, maxh=H-110):
    w, h = PI.open(os.path.join(IMG, name)).size
    s = min(maxw/w, maxh/h); return Image(os.path.join(IMG, name), w*s, h*s)

dic = json.load(open(os.path.join(IMG, "dicionario.json"), encoding="utf-8"))
S = []
S += [Paragraph("Sistema de Papelaria — Modelagem de Dados", H1),
      Paragraph("Atividade Final · Programação Visual · C# Windows Forms + MySQL", B), Spacer(1, 6),
      Paragraph("Conteúdo", H2),
      Paragraph("1. MER (modelo conceitual) — entidades, atributos, relacionamentos e cardinalidades<br/>"
                "2. Modelo físico — tabelas, tipos, chaves primárias, estrangeiras e restrições (gerado a partir do banco real)<br/>"
                "3. Dicionário de dados<br/>4. Decisões de modelagem", B),
      Paragraph("Integrantes", H2),
      Paragraph("<i>(preencher com o nome de todos os integrantes do grupo)</i>", B),
      PageBreak(),
      Paragraph("1. MER — Modelo Entidade-Relacionamento", H1), img("mer.png", maxh=H-100),
      PageBreak(),
      Paragraph("2. Modelo Físico", H1), img("modelo_fisico.png", maxh=H-100), PageBreak(),
      Paragraph("3. Dicionário de dados", H1)]

for t in dic["tabelas"]:
    rows = [["Coluna", "Tipo", "Nulo?", "Chave", "Observação"]]
    fkset = {c: f"{rt}.{rc}" for tt, c, rt, rc in dic["fks"] if tt == t}
    for name, ctype, nullable, key, extra in dic["colunas"][t]:
        k = {"PRI": "PK", "UNI": "UQ"}.get(key, "")
        if name in fkset: k = (k + "," if k else "") + "FK"
        obs = []
        if name in fkset: obs.append("→ " + fkset[name])
        if "auto_increment" in extra: obs.append("auto incremento")
        if "GENERATED" in extra.upper(): obs.append("coluna calculada")
        rows.append([name, ctype, "sim" if nullable == "YES" else "não", k, ", ".join(obs)])
    tb = Table(rows, colWidths=[110, 190, 40, 45, 190], repeatRows=1)
    tb.setStyle(TableStyle([("FONT", (0,0), (-1,-1), "DJ", 7.5), ("FONT", (0,0), (-1,0), "DJB", 7.5),
        ("BACKGROUND", (0,0), (-1,0), colors.HexColor("#1F4E79")), ("TEXTCOLOR", (0,0), (-1,0), colors.white),
        ("GRID", (0,0), (-1,-1), 0.3, colors.lightgrey), ("ROWBACKGROUNDS", (0,1), (-1,-1), [colors.white, colors.HexColor("#F3F6FA")])]))
    S.append(KeepTogether([Paragraph(t, H2), tb]))

S += [PageBreak(), Paragraph("4. Decisões de modelagem", H1)]
dec = [
 ("Relacionamentos N:N (4)", "<b>vendas ↔ produtos</b> (itens_venda), <b>pedidos_compra ↔ produtos</b> (itens_pedido_compra), "
  "<b>produtos ↔ fornecedores</b> (produto_fornecedor) e <b>promocoes ↔ produtos</b> (promocao_produto). Cada um é resolvido por tabela associativa "
  "com chave primária composta. Em itens_venda e itens_pedido_compra a tabela guarda atributos do relacionamento (quantidade, preço, desconto)."),
 ("Normalização (3FN)", "Não há atributos repetidos nem dependências transitivas: categoria, cliente, fornecedor e usuário ficam em tabelas próprias. "
  "O preço do item é copiado para itens_venda (preco_unitario) de propósito: preserva o valor praticado mesmo que o preço do produto mude depois. "
  "valor_total em vendas é um total derivado, gravado para consulta rápida e conferido pela soma dos itens; subtotal é coluna calculada (STORED)."),
 ("Estoque", "O saldo atual fica em estoque (1:1 com produtos) e todo movimento é registrado em movimentacoes_estoque (histórico auditável). "
  "CHECK (quantidade >= 0) impede saldo negativo também no banco."),
 ("Transações", "O registro de venda (cabeçalho, itens, baixa de estoque e histórico) acontece em uma única transação, com SELECT ... FOR UPDATE no saldo "
  "para evitar venda simultânea acima do estoque. Qualquer falha desfaz tudo (rollback)."),
 ("Exclusão lógica", "Clientes, fornecedores, produtos e usuários são inativados (campo ativo) em vez de apagados, preservando o histórico. "
  "Categorias só podem ser excluídas se não tiverem produtos (FK com RESTRICT)."),
 ("Integridade e segurança", "Chaves estrangeiras com ON DELETE RESTRICT/CASCADE/SET NULL conforme o caso, UNIQUE em CPF, CNPJ, código do produto e login, "
  "CHECK em preços, quantidades e percentuais. Senhas guardadas como SHA-256 com salt individual."),
 ("Escalabilidade e manutenção", "Índices em nome/categoria de produtos, data de vendas e movimentações por produto. Views (vw_estoque_baixo, vw_vendas_resumo) "
  "centralizam consultas de relatório. Aplicação em camadas: Model, DAO, Forms e classe de conexão."),
]
for t, x in dec: S += [Paragraph(t, H2), Paragraph(x, B)]
doc.build(S)
print("pdf ok")
