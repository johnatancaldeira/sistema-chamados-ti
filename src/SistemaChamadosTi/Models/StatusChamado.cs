using System.ComponentModel.DataAnnotations;

namespace SistemaChamadosTi.Models;

/// <summary>Status de um chamado no helpdesk.</summary>
public enum StatusChamado
{
    [Display(Name = "Aberto")]
    Aberto,

    [Display(Name = "Em atendimento")]
    EmAtendimento,

    [Display(Name = "Aguardando usuário")]
    AguardandoUsuario,

    [Display(Name = "Resolvido")]
    Resolvido,

    [Display(Name = "Fechado")]
    Fechado
}
