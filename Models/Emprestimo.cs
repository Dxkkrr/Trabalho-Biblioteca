using System;

namespace biblioteca.Models
{
    public class Emprestimo
    {
        public int Id { get; set; }

        public int UsuarioId { get; set; }
        public virtual Usuario Usuario { get; set; } = null!;

        public int LivroId { get; set; }
        public virtual Livro Livro { get; set; } = null!;

        public DateTime DataEmprestimo { get; set; } = DateTime.Now;
        public DateTime DataDevolucaoPrevista { get; set; }
        public DateTime? DataDevolucaoEfetiva { get; set; }
    }
}
