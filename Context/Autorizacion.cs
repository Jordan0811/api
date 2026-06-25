using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PracticaAPI_03.Context
{
    public class Autorizacion
    {
        [Key]
        public int id { get; set; }

        [Required]
        [StringLength(50)]
        public string numeroAutorizacion { get; set; } = string.Empty;

        [Required]
        public int servicioId { get; set; }

        [ForeignKey("servicioId")]
        public Servicio? servicio { get; set; }

        [Required]
        [StringLength(255)]
        public string pacienteNombre { get; set; } = string.Empty;

        [Required]
        public DateTime fechaEmision { get; set; }

        [Required]
        [StringLength(20)]
        public string estado { get; set; } = "Pendiente";

        public string? observaciones { get; set; }

        public DateTime? created_at { get; set; } = DateTime.Now;

        public DateTime? updated_at { get; set; }
    }
}
