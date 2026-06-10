using biblioteca.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace biblioteca.EndPoint
{
    public static class EPBibliotecaLivro
    {
        public static void MapLivroEndpoints(this WebApplication app)
        {
            app.MapGet("/livros", async (BibliotecaContext db) =>
            {
                var livros = await db.Livros
                    .Include(l => l.Autor)
                    .Include(l => l.Categoria)
                    .ToListAsync();
                return Results.Ok(livros);
            })
            .WithTags("Livros");

            app.MapGet("/livros/{id:int}", async (int id, BibliotecaContext db) =>
            {
                var livro = await db.Livros
                    .Include(l => l.Autor)
                    .Include(l => l.Categoria)
                    .FirstOrDefaultAsync(l => l.Id == id);

                return livro is not null ? Results.Ok(livro) : Results.NotFound("Livro não encontrado.");
            })
            .WithTags("Livros");

            app.MapPost("/livros", async (Livro novoLivro, BibliotecaContext db) =>
            {
                if (string.IsNullOrWhiteSpace(novoLivro.Titulo))
                    return Results.BadRequest("O título do livro é obrigatório.");

                if (novoLivro.AnoPublicacao <= 0)
                    return Results.BadRequest("O ano de publicação deve ser válido.");

                var autorExiste = await db.Autores.AnyAsync(a => a.Id == novoLivro.AutorId);
                if (!autorExiste)
                    return Results.BadRequest("Autor informado não existe.");

                var categoriaExiste = await db.Categorias.AnyAsync(c => c.Id == novoLivro.CategoriaId);
                if (!categoriaExiste)
                    return Results.BadRequest("Categoria informada não existe.");

                db.Livros.Add(novoLivro);
                await db.SaveChangesAsync();
                return Results.Created($"/livros/{novoLivro.Id}", novoLivro);
            })
            .WithTags("Livros");

            app.MapPut("/livros/{id:int}", async (int id, Livro livroAtualizado, BibliotecaContext db) =>
            {
                var livro = await db.Livros.FindAsync(id);

                if (livro is null)
                    return Results.NotFound("Livro não encontrado.");

                if (string.IsNullOrWhiteSpace(livroAtualizado.Titulo))
                    return Results.BadRequest("O título do livro é obrigatório.");

                if (livroAtualizado.AnoPublicacao <= 0)
                    return Results.BadRequest("O ano de publicação deve ser válido.");

                var autorExiste = await db.Autores.AnyAsync(a => a.Id == livroAtualizado.AutorId);
                if (!autorExiste)
                    return Results.BadRequest("Autor informado não existe.");

                var categoriaExiste = await db.Categorias.AnyAsync(c => c.Id == livroAtualizado.CategoriaId);
                if (!categoriaExiste)
                    return Results.BadRequest("Categoria informada não existe.");

                livro.Titulo = livroAtualizado.Titulo;
                livro.AnoPublicacao = livroAtualizado.AnoPublicacao;
                livro.ISBN = livroAtualizado.ISBN;
                livro.AutorId = livroAtualizado.AutorId;
                livro.CategoriaId = livroAtualizado.CategoriaId;

                await db.SaveChangesAsync();
                return Results.Ok(livro);
            })
            .WithTags("Livros");

            app.MapDelete("/livros/{id:int}", async (int id, BibliotecaContext db) =>
            {
                var livro = await db.Livros.FindAsync(id);

                if (livro is null)
                    return Results.NotFound("Livro não encontrado.");

                var possuiEmprestimos = await db.Emprestimos.AnyAsync(e => e.LivroId == id);
                if (possuiEmprestimos)
                    return Results.BadRequest("Não é possível excluir este livro, pois ele possui empréstimos cadastrados.");

                db.Livros.Remove(livro);
                await db.SaveChangesAsync();
                return Results.Ok("Livro excluído com sucesso.");
            })
            .WithTags("Livros");
        }
    }
}
