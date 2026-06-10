using biblioteca.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace biblioteca.EndPoint
{
    public static class EPBibliotecaCategoria
    {
        public static void MapCategoriaEndpoints(this WebApplication app)
        {
            app.MapGet("/categorias", async (BibliotecaContext db) =>
            {
                return Results.Ok(await db.Categorias.ToListAsync());
            })
            .WithTags("Categorias");

            app.MapGet("/categorias/{id:int}", async (int id, BibliotecaContext db) =>
            {
                var categoria = await db.Categorias.FindAsync(id);
                return categoria is not null ? Results.Ok(categoria) : Results.NotFound("Categoria não encontrada.");
            })
            .WithTags("Categorias");

            app.MapPost("/categorias", async (Categoria novaCategoria, BibliotecaContext db) =>
            {
                if (string.IsNullOrWhiteSpace(novaCategoria.Nome))
                    return Results.BadRequest("O nome da categoria é obrigatório.");

                db.Categorias.Add(novaCategoria);
                await db.SaveChangesAsync();
                return Results.Created($"/categorias/{novaCategoria.Id}", novaCategoria);
            })
            .WithTags("Categorias");

            app.MapPut("/categorias/{id:int}", async (int id, Categoria categoriaAtualizada, BibliotecaContext db) =>
            {
                var categoria = await db.Categorias.FindAsync(id);

                if (categoria is null)
                    return Results.NotFound("Categoria não encontrada.");

                if (string.IsNullOrWhiteSpace(categoriaAtualizada.Nome))
                    return Results.BadRequest("O nome da categoria é obrigatório.");

                categoria.Nome = categoriaAtualizada.Nome;
                categoria.Descricao = categoriaAtualizada.Descricao;

                await db.SaveChangesAsync();
                return Results.Ok(categoria);
            })
            .WithTags("Categorias");

            app.MapDelete("/categorias/{id:int}", async (int id, BibliotecaContext db) =>
            {
                var categoria = await db.Categorias.FindAsync(id);

                if (categoria is null)
                    return Results.NotFound("Categoria não encontrada.");

                var possuiLivros = await db.Livros.AnyAsync(l => l.CategoriaId == id);
                if (possuiLivros)
                    return Results.BadRequest("Não é possível excluir esta categoria, pois ela possui livros cadastrados.");

                db.Categorias.Remove(categoria);
                await db.SaveChangesAsync();
                return Results.Ok("Categoria excluída com sucesso.");
            })
            .WithTags("Categorias");
        }
    }
}
