using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace biblioteca.Models
{
    public class Categoria
    {
        public int Id { get; set; }

        [Required]
        [StringLength(80)]
        public string Nome { get; set; } = string.Empty;

        [StringLength(200)]
        public string Descricao { get; set; } = string.Empty;

        [JsonIgnore]
        public virtual ICollection<Livro> Livros { get; set; } = new List<Livro>();
    }
}
