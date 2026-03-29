using System.ComponentModel.DataAnnotations;

namespace TrabajoCiclo3.Models
{
    public abstract class BaseEntity
    {
        [Key]
        public int Id { get; set; }

        public bool EsActivo { get; set; } = true;
    }
}
