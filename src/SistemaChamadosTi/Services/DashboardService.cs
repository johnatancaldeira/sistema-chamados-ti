using SistemaChamadosTi.Models;

namespace SistemaChamadosTi.Services;

/// <summary>
/// Regras de cálculo do dashboard, separadas do controller para
/// poderem ser testadas sem banco de dados.
/// </summary>
public static class DashboardService
{
    public static DashboardViewModel Calcular(IEnumerable<Chamado> chamados)
    {
        var lista = chamados.ToList();
        return new DashboardViewModel
        {
            Total = lista.Count,
            Abertos = lista.Count(c => c.Status == StatusChamado.Aberto),
            EmAtendimento = lista.Count(c => c.Status == StatusChamado.EmAtendimento),
            AguardandoUsuario = lista.Count(c => c.Status == StatusChamado.AguardandoUsuario),
            Resolvidos = lista.Count(c => c.Status == StatusChamado.Resolvido),
            Fechados = lista.Count(c => c.Status == StatusChamado.Fechado),
            // Chamados críticos são os de prioridade Alta ou Crítica que ainda não foram resolvidos.
            Criticos = lista.Count(c => !c.EstaResolvido &&
                (c.Prioridade == PrioridadeChamado.Alta || c.Prioridade == PrioridadeChamado.Critica)),
            UltimosChamados = lista.OrderByDescending(c => c.Id).Take(5).ToList()
        };
    }
}
