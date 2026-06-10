using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace biblioteca.Models
{
    public class Livro
    {
        public int Id { get; set; }

        [Required]
        [StringLength(120)]
        public string Titulo { get; set; } = string.Empty;

        public int AnoPublicacao { get; set; }

        [StringLength(30)]
        public string ISBN { get; set; } = string.Empty;

        public int AutorId { get; set; }
        public virtual Autor Autor { get; set; } = null!;

        public int CategoriaId { get; set; }
        public virtual Categoria Categoria { get; set; } = null!;

        [JsonIgnore]
        public virtual ICollection<Emprestimo> Emprestimos { get; set; } = new List<Emprestimo>();
    }
}
