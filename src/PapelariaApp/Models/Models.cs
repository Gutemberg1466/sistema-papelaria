namespace PapelariaApp.Models;

public class Usuario
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public string Login { get; set; }
    public string Perfil { get; set; }
    public bool Ativo { get; set; } = true;
}

public class Cliente
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public string Cpf { get; set; }
    public string Email { get; set; }
    public string Telefone { get; set; }
    public string Endereco { get; set; }
    public bool Ativo { get; set; } = true;
    public override string ToString() => Nome;
}

public class Categoria
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public string Descricao { get; set; }
    public override string ToString() => Nome;
}

public class Fornecedor
{
    public int Id { get; set; }
    public string RazaoSocial { get; set; }
    public string Cnpj { get; set; }
    public string Email { get; set; }
    public string Telefone { get; set; }
    public string Endereco { get; set; }
    public bool Ativo { get; set; } = true;
}

public class Produto
{
    public int Id { get; set; }
    public string Codigo { get; set; }
    public string Nome { get; set; }
    public string Descricao { get; set; }
    public int CategoriaId { get; set; }
    public string CategoriaNome { get; set; }
    public decimal PrecoCusto { get; set; }
    public decimal PrecoVenda { get; set; }
    public bool Ativo { get; set; } = true;
    public int Quantidade { get; set; }
    public int EstoqueMinimo { get; set; } = 5;
    public bool EstoqueBaixo => Quantidade <= EstoqueMinimo;

    public string Resumo => $"{Codigo} - {Nome}  (R$ {PrecoVenda:N2} | estoque: {Quantidade})";
    public override string ToString() => Resumo;
}

public class ItemVenda
{
    public int ProdutoId { get; set; }
    public string Codigo { get; set; }
    public string ProdutoNome { get; set; }
    public int Quantidade { get; set; }
    public decimal PrecoUnitario { get; set; }
    public decimal Desconto { get; set; }
    public decimal Subtotal => Quantidade * PrecoUnitario - Desconto;
}

public class Venda
{
    public int Id { get; set; }
    public int? ClienteId { get; set; }
    public int UsuarioId { get; set; }
    public DateTime DataVenda { get; set; } = DateTime.Now;
    public string FormaPagamento { get; set; }
    public decimal ValorTotal => Itens.Sum(i => i.Subtotal);
    public List<ItemVenda> Itens { get; set; } = new();
}

public class VendaResumo
{
    public int Id { get; set; }
    public DateTime DataVenda { get; set; }
    public string Cliente { get; set; }
    public string Vendedor { get; set; }
    public string FormaPagamento { get; set; }
    public int QtdItens { get; set; }
    public decimal ValorTotal { get; set; }
}

public class Movimentacao
{
    public DateTime Data { get; set; }
    public string Tipo { get; set; }
    public int Quantidade { get; set; }
    public string Motivo { get; set; }
    public string Usuario { get; set; }
}

public class ProdutoVendido
{
    public string Produto { get; set; }
    public int QuantidadeVendida { get; set; }
    public decimal Total { get; set; }
}
