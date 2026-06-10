using biblioteca.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace biblioteca.EndPoint
{
    public static class EPBibliotecaUsuario
    {
        public static void MapUsuarioEndpoints(this WebApplication app)
        {
            app.MapGet("/usuarios", async (BibliotecaContext db) =>
            {
                return Results.Ok(await db.Usuarios.ToListAsync());
            })
            .WithTags("Usuários");

            app.MapGet("/usuarios/{id:int}", async (int id, BibliotecaContext db) =>
            {
                var usuario = await db.Usuarios.FindAsync(id);
                return usuario is not null ? Results.Ok(usuario) : Results.NotFound("Usuário não encontrado.");
            })
            .WithTags("Usuários");

            app.MapPost("/usuarios", async (Usuario novoUsuario, BibliotecaContext db) =>
            {
                if (string.IsNullOrWhiteSpace(novoUsuario.Nome))
                    return Results.BadRequest("O nome do usuário é obrigatório.");

                if (string.IsNullOrWhiteSpace(novoUsuario.Email))
                    return Results.BadRequest("O e-mail do usuário é obrigatório.");

                var emailJaExiste = await db.Usuarios.AnyAsync(u => u.Email == novoUsuario.Email);
                if (emailJaExiste)
                    return Results.BadRequest("Já existe um usuário cadastrado com este e-mail.");

                db.Usuarios.Add(novoUsuario);
                await db.SaveChangesAsync();
                return Results.Created($"/usuarios/{novoUsuario.Id}", novoUsuario);
            })
            .WithTags("Usuários");

            app.MapPut("/usuarios/{id:int}", async (int id, Usuario usuarioAtualizado, BibliotecaContext db) =>
            {
                var usuario = await db.Usuarios.FindAsync(id);

                if (usuario is null)
                    return Results.NotFound("Usuário não encontrado.");

                if (string.IsNullOrWhiteSpace(usuarioAtualizado.Nome))
                    return Results.BadRequest("O nome do usuário é obrigatório.");

                if (string.IsNullOrWhiteSpace(usuarioAtualizado.Email))
                    return Results.BadRequest("O e-mail do usuário é obrigatório.");

                var emailJaExiste = await db.Usuarios.AnyAsync(u => u.Email == usuarioAtualizado.Email && u.Id != id);
                if (emailJaExiste)
                    return Results.BadRequest("Já existe outro usuário cadastrado com este e-mail.");

                usuario.Nome = usuarioAtualizado.Nome;
                usuario.Email = usuarioAtualizado.Email;
                usuario.Telefone = usuarioAtualizado.Telefone;

                await db.SaveChangesAsync();
                return Results.Ok(usuario);
            })
            .WithTags("Usuários");

            app.MapDelete("/usuarios/{id:int}", async (int id, BibliotecaContext db) =>
            {
                var usuario = await db.Usuarios.FindAsync(id);

                if (usuario is null)
                    return Results.NotFound("Usuário não encontrado.");

                var possuiEmprestimos = await db.Emprestimos.AnyAsync(e => e.UsuarioId == id);
                if (possuiEmprestimos)
                    return Results.BadRequest("Não é possível excluir este usuário, pois ele possui empréstimos cadastrados.");

                db.Usuarios.Remove(usuario);
                await db.SaveChangesAsync();
                return Results.Ok("Usuário excluído com sucesso.");
            })
            .WithTags("Usuários");
        }
    }
}
