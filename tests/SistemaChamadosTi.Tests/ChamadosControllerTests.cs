using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SistemaChamadosTi.Controllers;
using SistemaChamadosTi.Data;
using SistemaChamadosTi.Models;

namespace SistemaChamadosTi.Tests;

public class ChamadosControllerTests
{
    [Fact]
    public async Task Edit_DevePersistirResolucaoEPreservarPrioridadeEHistorico()
    {
        await using var conexao = new SqliteConnection("Data Source=:memory:");
        await conexao.OpenAsync();
        var opcoes = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(conexao)
            .Options;

        var chamado = new Chamado
        {
            Titulo = "Impressora não imprime",
            Descricao = "O setor não consegue emitir documentos.",
            Categoria = CategoriaChamado.Impressora,
            Prioridade = PrioridadeChamado.Alta,
            Status = StatusChamado.Aberto,
        };
        const string mensagem = "Fila de impressão limpa; impressão de teste concluída.";

        await using (var contexto = new AppDbContext(opcoes))
        {
            await contexto.Database.EnsureCreatedAsync();
            var chamados = new ChamadosController(contexto);
            var comentarios = new ComentariosController(contexto);

            Assert.IsType<RedirectToActionResult>(await chamados.Create(chamado));
            Assert.IsType<RedirectToActionResult>(await comentarios.Create(new Comentario
            {
                ChamadoId = chamado.Id,
                Autor = "Técnico de exemplo",
                Mensagem = mensagem,
            }));
        }

        await using (var contexto = new AppDbContext(opcoes))
        {
            var edicao = await contexto.Chamados.AsNoTracking().SingleAsync(c => c.Id == chamado.Id);
            Assert.Equal(StatusChamado.Aberto, edicao.Status);
            Assert.False(edicao.EstaResolvido);

            edicao.Status = StatusChamado.Resolvido;
            var resultado = Assert.IsType<RedirectToActionResult>(
                await new ChamadosController(contexto).Edit(edicao.Id, edicao));

            Assert.Equal(nameof(ChamadosController.Index), resultado.ActionName);
        }

        await using (var contexto = new AppDbContext(opcoes))
        {
            var resultado = Assert.IsType<ViewResult>(
                await new ChamadosController(contexto).Details(chamado.Id));
            var salvo = Assert.IsType<Chamado>(resultado.Model);

            Assert.Equal(StatusChamado.Resolvido, salvo.Status);
            Assert.True(salvo.EstaResolvido);
            Assert.Equal(PrioridadeChamado.Alta, salvo.Prioridade);
            Assert.Equal(mensagem, Assert.Single(salvo.Comentarios).Mensagem);
        }
    }
}
