using SistemaChamadosTi.Models;
using SistemaChamadosTi.Services;

namespace SistemaChamadosTi.Tests;

public class DashboardServiceTests
{
    [Fact]
    public void Calcular_DeveContarChamadosPorStatus()
    {
        var chamados = new List<Chamado>
        {
            new() { Titulo = "C-1", Status = StatusChamado.Aberto, Prioridade = PrioridadeChamado.Baixa },
            new() { Titulo = "C-2", Status = StatusChamado.Aberto, Prioridade = PrioridadeChamado.Media },
            new() { Titulo = "C-3", Status = StatusChamado.EmAtendimento, Prioridade = PrioridadeChamado.Alta },
            new() { Titulo = "C-4", Status = StatusChamado.AguardandoUsuario, Prioridade = PrioridadeChamado.Media },
            new() { Titulo = "C-5", Status = StatusChamado.Resolvido, Prioridade = PrioridadeChamado.Baixa },
            new() { Titulo = "C-6", Status = StatusChamado.Fechado, Prioridade = PrioridadeChamado.Media },
        };

        var resultado = DashboardService.Calcular(chamados);

        Assert.Equal(6, resultado.Total);
        Assert.Equal(2, resultado.Abertos);
        Assert.Equal(1, resultado.EmAtendimento);
        Assert.Equal(1, resultado.AguardandoUsuario);
        Assert.Equal(1, resultado.Resolvidos);
        Assert.Equal(1, resultado.Fechados);
    }

    [Fact]
    public void Calcular_ComListaVazia_DeveRetornarZeros()
    {
        var resultado = DashboardService.Calcular(new List<Chamado>());

        Assert.Equal(0, resultado.Total);
        Assert.Equal(0, resultado.Abertos);
        Assert.Equal(0, resultado.EmAtendimento);
        Assert.Equal(0, resultado.AguardandoUsuario);
        Assert.Equal(0, resultado.Resolvidos);
        Assert.Equal(0, resultado.Fechados);
        Assert.Equal(0, resultado.Criticos);
    }

    [Fact]
    public void Calcular_DeveContarApenasCriticosNaoResolvidos()
    {
        var chamados = new List<Chamado>
        {
            new() { Titulo = "C-1", Status = StatusChamado.Aberto, Prioridade = PrioridadeChamado.Alta },
            new() { Titulo = "C-2", Status = StatusChamado.EmAtendimento, Prioridade = PrioridadeChamado.Critica },
            new() { Titulo = "C-3", Status = StatusChamado.Resolvido, Prioridade = PrioridadeChamado.Alta },
            new() { Titulo = "C-4", Status = StatusChamado.Fechado, Prioridade = PrioridadeChamado.Critica },
            new() { Titulo = "C-5", Status = StatusChamado.Aberto, Prioridade = PrioridadeChamado.Baixa },
        };

        var resultado = DashboardService.Calcular(chamados);

        // Só os 2 primeiros contam: os outros 2 críticos já foram resolvidos/fechados.
        Assert.Equal(2, resultado.Criticos);
    }

    [Fact]
    public void Calcular_DeveTrazerAteCincoUltimosChamados()
    {
        var chamados = Enumerable.Range(1, 8)
            .Select(i => new Chamado { Id = i, Titulo = $"C-{i}", Status = StatusChamado.Aberto, Prioridade = PrioridadeChamado.Baixa })
            .ToList();

        var resultado = DashboardService.Calcular(chamados);

        Assert.Equal(5, resultado.UltimosChamados.Count);
        Assert.Equal(8, resultado.UltimosChamados.First().Id);
    }
}
