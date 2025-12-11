using System.ComponentModel.DataAnnotations;

namespace ProjetoCursoC_.Models
{
    public class Personagem
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório")]
        [MaxLength(50, ErrorMessage = "O nome não pode exceder 50 caracteres")]
         public string Nome { get; set; }

        [Required(ErrorMessage = "O tipo é obrigatório")]
        [MaxLength(50, ErrorMessage = "O tipo não pode exceder 50 caracteres")]
        public string Tipo { get; set; }
    }
}