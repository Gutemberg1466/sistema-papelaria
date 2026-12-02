using PapelariaApp.Models;

namespace PapelariaApp.Util;

/// <summary>Guarda o usuário logado e as permissões por perfil.</summary>
public static class Sessao
{
    public static Usuario Atual { get; set; }

    public static bool EhAdmin => Atual?.Perfil == "ADMIN";
    public static bool PodeVender => Atual?.Perfil is "ADMIN" or "VENDEDOR";
    public static bool PodeGerirEstoque => Atual?.Perfil is "ADMIN" or "ESTOQUISTA";
}
