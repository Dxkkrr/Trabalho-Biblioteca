using biblioteca.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace biblioteca.EndPoint
{
    public static class EPBibliotecaAutor
    {
        public static void MapAutorEndpoints(this WebApplication app)
        {
            app.MapGet("/autores", async (BibliotecaContext db) =>
            {
                return Results.Ok(await db.Autores.ToListAsync());
            })
            .WithTags("Autores");

            app.MapGet("/autores/{id:int}", async (int id, BibliotecaContext db) =>
            {
                var autor = await db.Autores.FindAsync(id);
                return autor is not null ? Results.Ok(autor) : Results.NotFound("Autor não encontrado.");
            })
            .WithTags("Autores");

            app.MapPost("/autores", async (Autor novoAutor, BibliotecaContext db) =>
            {
                if (string.IsNullOrWhiteSpace(novoAutor.Nome))
                    return Results.BadRequest("O nome do autor é obrigatório.");

                if (string.IsNullOrWhiteSpace(novoAutor.Nacionalidade))
                    return Results.BadRequest("A nacionalidade do autor é obrigatória.");

                db.Autores.Add(novoAutor);
                await db.SaveChangesAsync();
                return Results.Created($"/autores/{novoAutor.Id}", novoAutor);
            })
            .WithTags("Autores");

            app.MapPut("/autores/{id:int}", async (int id, Autor autorAtualizado, BibliotecaContext db) =>
            {
                var autor = await db.Autores.FindAsync(id);

                if (autor is null)
                    return Results.NotFound("Autor não encontrado.");

                if (string.IsNullOrWhiteSpace(autorAtualizado.Nome))
                    return Results.BadRequest("O nome do autor é obrigatório.");

                if (string.IsNullOrWhiteSpace(autorAtualizado.Nacionalidade))
                    return Results.BadRequest("A nacionalidade do autor é obrigatória.");

                autor.Nome = autorAtualizado.Nome;
                autor.Nacionalidade = autorAtualizado.Nacionalidade;
                autor.DataNascimento = autorAtualizado.DataNascimento;

                await db.SaveChangesAsync();
                return Results.Ok(autor);
            })
            .WithTags("Autores");

            app.MapDelete("/autores/{id:int}", async (int id, BibliotecaContext db) =>
            {
                var autor = await db.Autores.FindAsync(id);

                if (autor is null)
                    return Results.NotFound("Autor não encontrado.");

                var possuiLivros = await db.Livros.AnyAsync(l => l.AutorId == id);
                if (possuiLivros)
                    return Results.BadRequest("Não é possível excluir este autor, pois ele possui livros cadastrados.");

                db.Autores.Remove(autor);
                await db.SaveChangesAsync();
                return Results.Ok("Autor excluído com sucesso.");
            })
            .WithTags("Autores");
        }
    }
}
