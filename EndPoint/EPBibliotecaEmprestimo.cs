using biblioteca.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace biblioteca.EndPoint
{
    public static class EPBibliotecaEmprestimo
    {
        public static void MapEmprestimoEndpoints(this WebApplication app)
        {
            app.MapGet("/emprestimos", async (BibliotecaContext db) =>
            {
                return Results.Ok(await db.Emprestimos
                    .Include(e => e.Livro)
                    .Include(e => e.Usuario)
                    .ToListAsync());
            })
            .WithTags("Empréstimos");

            app.MapGet("/emprestimos/{id:int}", async (int id, BibliotecaContext db) =>
            {
                var emprestimo = await db.Emprestimos
                    .Include(e => e.Livro)
                    .Include(e => e.Usuario)
                    .FirstOrDefaultAsync(e => e.Id == id);

                return emprestimo is not null ? Results.Ok(emprestimo) : Results.NotFound("Empréstimo não encontrado.");
            })
            .WithTags("Empréstimos");

            app.MapPost("/emprestimos", async (Emprestimo novoEmprestimo, BibliotecaContext db) =>
            {
                var validacao = await ValidarEmprestimo(novoEmprestimo, db);
                if (validacao is not null)
                    return validacao;

                db.Emprestimos.Add(novoEmprestimo);
                await db.SaveChangesAsync();
                return Results.Created($"/emprestimos/{novoEmprestimo.Id}", novoEmprestimo);
            })
            .WithTags("Empréstimos");

            app.MapPut("/emprestimos/{id:int}", async (int id, Emprestimo emprestimoAtualizado, BibliotecaContext db) =>
            {
                var emprestimo = await db.Emprestimos.FindAsync(id);

                if (emprestimo is null)
                    return Results.NotFound("Empréstimo não encontrado.");

                var validacao = await ValidarEmprestimo(emprestimoAtualizado, db);
                if (validacao is not null)
                    return validacao;

                emprestimo.UsuarioId = emprestimoAtualizado.UsuarioId;
                emprestimo.LivroId = emprestimoAtualizado.LivroId;
                emprestimo.DataEmprestimo = emprestimoAtualizado.DataEmprestimo;
                emprestimo.DataDevolucaoPrevista = emprestimoAtualizado.DataDevolucaoPrevista;
                emprestimo.DataDevolucaoEfetiva = emprestimoAtualizado.DataDevolucaoEfetiva;

                await db.SaveChangesAsync();
                return Results.Ok(emprestimo);
            })
            .WithTags("Empréstimos");

            app.MapDelete("/emprestimos/{id:int}", async (int id, BibliotecaContext db) =>
            {
                var emprestimo = await db.Emprestimos.FindAsync(id);

                if (emprestimo is null)
                    return Results.NotFound("Empréstimo não encontrado.");

                db.Emprestimos.Remove(emprestimo);
                await db.SaveChangesAsync();
                return Results.Ok("Empréstimo excluído com sucesso.");
            })
            .WithTags("Empréstimos");
        }

        private static async Task<IResult?> ValidarEmprestimo(Emprestimo emprestimo, BibliotecaContext db)
        {
            var usuarioExiste = await db.Usuarios.AnyAsync(u => u.Id == emprestimo.UsuarioId);
            if (!usuarioExiste)
                return Results.BadRequest("Usuário informado não existe.");

            var livroExiste = await db.Livros.AnyAsync(l => l.Id == emprestimo.LivroId);
            if (!livroExiste)
                return Results.BadRequest("Livro informado não existe.");

            if (emprestimo.DataDevolucaoPrevista <= emprestimo.DataEmprestimo)
                return Results.BadRequest("A data de devolução prevista deve ser maior que a data do empréstimo.");

            return null;
        }
    }
}
