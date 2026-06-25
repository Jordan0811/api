using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PracticaAPI_03.Context
{
    public class Servicio
    {
        [Key]
        public int id { get; set; }

        [Required]
        [StringLength(10)]
        public string codigo { get; set; }

        [Required]
        [StringLength(500)]
        public string nombre { get; set; }

        [Required]
        [Column(TypeName = "decimal(8,2)")]
        public decimal precio { get; set; }

        [Required]
        public bool estado { get; set; }

        [Required]
        public bool requiereAutorizacion { get; set; }

        public DateTime? created_at { get; set; } = DateTime.Now;

        public DateTime? updated_at { get; set; }
    }
}
