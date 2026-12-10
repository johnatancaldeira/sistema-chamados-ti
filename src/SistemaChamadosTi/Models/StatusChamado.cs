using System.ComponentModel.DataAnnotations;

namespace SistemaChamadosTi.Models;

/// <summary>Status de um chamado no helpdesk.</summary>
public enum StatusChamado
{
    Aberto,
    [Display(Name = "Em atendimento")]
    EmAtendimento,
    [Display(Name = "Aguardando usuário")]
    AguardandoUsuario,
    Resolvido,
    Fechado
}
