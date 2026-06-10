using biblioteca.Models;
using Microsoft.EntityFrameworkCore;

namespace biblioteca
{
    public class BibliotecaContext : DbContext
    {
        public DbSet<Autor> Autores { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Livro> Livros { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Emprestimo> Emprestimos { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=biblioteca.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            foreach (var foreignKey in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            {
                foreignKey.DeleteBehavior = DeleteBehavior.Restrict;
            }

            modelBuilder.Entity<Categoria>().HasData(
                new Categoria { Id = 1, Nome = "Ficção Científica", Descricao = "Livros de ficção espacial e tecnológica" },
                new Categoria { Id = 2, Nome = "Romance", Descricao = "Livros com histórias de romance" }
            );

            modelBuilder.Entity<Autor>().HasData(
                new Autor { Id = 1, Nome = "Isaac Asimov", Nacionalidade = "Americana" },
                new Autor { Id = 2, Nome = "Machado de Assis", Nacionalidade = "Brasileira" }
            );

            modelBuilder.Entity<Usuario>().HasData(
                new Usuario { Id = 1, Nome = "Thiago", Email = "thiago@email.com", Telefone = "14999999999", DataCadastro = new DateTime(2026, 5, 26) },
                new Usuario { Id = 2, Nome = "Paula", Email = "paula@email.com", Telefone = "14988888888", DataCadastro = new DateTime(2026, 5, 26) }
            );

            modelBuilder.Entity<Livro>().HasData(
                new Livro { Id = 1, Titulo = "Fundação", AnoPublicacao = 1951, ISBN = "9788525052247", AutorId = 1, CategoriaId = 1 },
                new Livro { Id = 2, Titulo = "Dom Casmurro", AnoPublicacao = 1899, ISBN = "9788535910663", AutorId = 2, CategoriaId = 2 }
            );

            modelBuilder.Entity<Emprestimo>().HasData(
                new Emprestimo
                {
                    Id = 1,
                    UsuarioId = 1,
                    LivroId = 1,
                    DataEmprestimo = new DateTime(2026, 5, 26),
                    DataDevolucaoPrevista = new DateTime(2026, 6, 9),
                    DataDevolucaoEfetiva = null
                }
            );
        }
    }
}
