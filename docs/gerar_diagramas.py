#!/usr/bin/env python3
"""
Gera os diagramas do projeto (MER conceitual e modelo físico) com Graphviz.
O modelo físico é lido direto do banco MySQL, então sempre reflete o script SQL.
Uso:  python3 gerar_diagramas.py [usuario_mysql] [senha_mysql]
Requer: graphviz (dot) e o cliente `mysql`/`mariadb` no PATH.
"""
import subprocess, sys, os, shutil, html

OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "img")
os.makedirs(OUT, exist_ok=True)
USER = sys.argv[1] if len(sys.argv) > 1 else "root"
PWD = sys.argv[2] if len(sys.argv) > 2 else ""
CLI = shutil.which("mysql") or shutil.which("mariadb")

def q(sql):
    cmd = [CLI, f"-u{USER}", "-N", "-B", "papelaria", "-e", sql]
    if PWD: cmd.insert(2, f"-p{PWD}")
    out = subprocess.check_output(cmd, text=True)
    return [l.split("\t") for l in out.rstrip("\n").split("\n") if l]

def dot(src, name, dpi=130):
    p = os.path.join(OUT, name + ".dot")
    open(p, "w", encoding="utf-8").write(src)
    subprocess.check_call(["dot", "-Tpng", f"-Gdpi={dpi}", p, "-o", os.path.join(OUT, name + ".png")])

# ------------------------------------------------------------------ MER conceitual (notação Chen adaptada)
ENT = {
 "Usuario": ("Usuário", ["id", "nome", "login", "senha (hash + salt)", "perfil", "ativo"]),
 "Cliente": ("Cliente", ["id", "nome", "cpf", "email", "telefone", "endereço", "ativo"]),
 "Categoria": ("Categoria", ["id", "nome", "descrição"]),
 "Fornecedor": ("Fornecedor", ["id", "razão social", "cnpj", "email", "telefone", "endereço", "ativo"]),
 "Produto": ("Produto", ["id", "código", "nome", "descrição", "preço de custo", "preço de venda", "ativo"]),
 "Estoque": ("Estoque", ["quantidade", "estoque mínimo", "atualizado em"]),
 "Mov": ("Movimentação de Estoque", ["id", "tipo (entrada/saída)", "quantidade", "motivo", "data"]),
 "Venda": ("Venda", ["id", "data", "forma de pagamento", "valor total"]),
 "Pedido": ("Pedido de Compra", ["id", "data", "status", "valor total"]),
 "Promocao": ("Promoção", ["id", "nome", "% de desconto", "data início", "data fim", "ativa"]),
}
# (nome, entidade A, card A, entidade B, card B, atributos do relacionamento, é N:N)
REL = [
 ("classifica", "Categoria", "1", "Produto", "N", [], False),
 ("possui", "Produto", "1", "Estoque", "1", [], False),
 ("gera", "Produto", "1", "Mov", "N", [], False),
 ("registra", "Usuario", "1", "Mov", "N", [], False),
 ("realiza", "Usuario", "1", "Venda", "N", [], False),
 ("compra", "Cliente", "0..1", "Venda", "N", [], False),
 ("contém", "Venda", "N", "Produto", "N", ["quantidade", "preço unitário", "desconto", "subtotal"], True),
 ("emite", "Usuario", "1", "Pedido", "N", [], False),
 ("recebe", "Fornecedor", "1", "Pedido", "N", [], False),
 ("solicita", "Pedido", "N", "Produto", "N", ["quantidade", "preço de custo"], True),
 ("fornece", "Fornecedor", "N", "Produto", "N", ["preço do fornecedor"], True),
 ("aplica-se a", "Promocao", "N", "Produto", "N", [], True),
]

def ent_node(key):
    nome, attrs = ENT[key]
    rows = "".join(
        f'<TR><TD ALIGN="LEFT"><FONT POINT-SIZE="10">{"<U>"+a+"</U>" if a == "id" else a}</FONT></TD></TR>' for a in attrs)
    return (f'{key} [shape=plain, label=<<TABLE BORDER="1" CELLBORDER="0" CELLSPACING="0" CELLPADDING="3" BGCOLOR="#FFFFFF">'
            f'<TR><TD BGCOLOR="#1F4E79"><FONT COLOR="white"><B>{html.escape(nome)}</B></FONT></TD></TR>{rows}</TABLE>>];')

g = ['graph MER { layout=dot; rankdir=LR; nodesep=0.45; ranksep=1.0; splines=true; fontname="DejaVu Sans";',
     'node [fontname="DejaVu Sans"]; edge [fontname="DejaVu Sans", fontsize=11, fontcolor="#C00000"];']
g += [ent_node(k) for k in ENT]
for i, (nome, a, ca, b, cb, attrs, nn) in enumerate(REL):
    extra = "".join(f'<BR/><FONT POINT-SIZE="9" COLOR="#555555">{html.escape(x)}</FONT>' for x in attrs)
    peri = 2 if nn else 1
    g.append(f'R{i} [shape=diamond, style=filled, fillcolor="{"#FFE699" if nn else "#DDEBF7"}", peripheries={peri}, '
             f'label=<<FONT POINT-SIZE="10"><B>{html.escape(nome)}</B></FONT>{extra}>];')
    g.append(f'{a} -- R{i} [label="{ca}", headlabel="", labeldistance=2];')
    g.append(f'R{i} -- {b} [label="{cb}"];')
g.append('labelloc=t; label=<<B>MER — Sistema de Papelaria</B><BR/><FONT POINT-SIZE="10">Losangos amarelos (borda dupla) = relacionamentos N:N com atributos (viram tabelas associativas)</FONT>>; fontsize=16; }')
dot("\n".join(g), "mer", dpi=110)

# ------------------------------------------------------------------ Modelo físico (lido do banco)
tabs = [r[0] for r in q("SELECT table_name FROM information_schema.tables WHERE table_schema='papelaria' AND table_type='BASE TABLE' ORDER BY 1")]
cols = {t: q(f"SELECT column_name, column_type, is_nullable, column_key, COALESCE(extra,'') "
             f"FROM information_schema.columns WHERE table_schema='papelaria' AND table_name='{t}' ORDER BY ordinal_position") for t in tabs}
fks = q("SELECT table_name, column_name, referenced_table_name, referenced_column_name FROM information_schema.key_column_usage "
        "WHERE table_schema='papelaria' AND referenced_table_name IS NOT NULL ORDER BY 1,2")
fkcols = {(t, c) for t, c, _, _ in fks}

d = ['digraph FIS { rankdir=LR; nodesep=0.5; ranksep=1.3; splines=true; fontname="DejaVu Sans";',
     'node [shape=plain, fontname="DejaVu Sans"]; edge [arrowhead=tee, arrowtail=crow, dir=both, color="#555555"];']
for t in tabs:
    rows = ""
    for name, ctype, nullable, key, extra in cols[t]:
        tags = []
        if key == "PRI": tags.append("PK")
        if (t, name) in fkcols: tags.append("FK")
        if key == "UNI": tags.append("UQ")
        tag = ",".join(tags)
        nn = "" if nullable == "YES" else " NN"
        color = "#FFF2CC" if "PK" in tags else ("#E2EFDA" if "FK" in tags else "#FFFFFF")
        gen = " (calc.)" if "GENERATED" in extra.upper() else ""
        rows += (f'<TR><TD ALIGN="LEFT" BGCOLOR="{color}" PORT="{name}"><FONT POINT-SIZE="9">{html.escape(name)}{gen}</FONT></TD>'
                 f'<TD ALIGN="LEFT" BGCOLOR="{color}"><FONT POINT-SIZE="8" COLOR="#444444">{html.escape(ctype)}{nn}</FONT></TD>'
                 f'<TD BGCOLOR="{color}"><FONT POINT-SIZE="8">{("<B>"+tag+"</B>") if tag else "&nbsp;"}</FONT></TD></TR>')
    d.append(f'{t} [label=<<TABLE BORDER="1" CELLBORDER="1" CELLSPACING="0" CELLPADDING="2">'
             f'<TR><TD COLSPAN="3" BGCOLOR="#1F4E79"><FONT COLOR="white" POINT-SIZE="11"><B>{t}</B></FONT></TD></TR>{rows}</TABLE>>];')
for t, c, rt, rc in fks:
    d.append(f'{t}:{c} -> {rt}:{rc};')
d.append('labelloc=t; label=<<B>Modelo físico — banco papelaria (MySQL)</B><BR/><FONT POINT-SIZE="10">PK = chave primária · FK = chave estrangeira · UQ = única · NN = não nulo</FONT>>; fontsize=16; }')
dot("\n".join(d), "modelo_fisico", dpi=120)

# dicionário de dados em JSON simples para o PDF
import json
json.dump({"tabelas": tabs, "colunas": cols, "fks": fks}, open(os.path.join(OUT, "dicionario.json"), "w", encoding="utf-8"), ensure_ascii=False)
print("ok:", os.listdir(OUT))
