namespace PapelariaApp.Util;

/// <summary>Erro de validação / regra de negócio que deve ser mostrado ao usuário como aviso.</summary>
public class RegraNegocioException : Exception
{
    public RegraNegocioException(string mensagem) : base(mensagem) { }
}
