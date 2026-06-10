using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace biblioteca.Models
{
    public class Autor
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [StringLength(80)]
        public string Nacionalidade { get; set; } = string.Empty;

        public DateTime? DataNascimento { get; set; }

        [JsonIgnore]
        public virtual ICollection<Livro> Livros { get; set; } = new List<Livro>();
    }
}
