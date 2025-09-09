using System.ComponentModel.DataAnnotations;

namespace ECommerceMonolitico.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string PasswordHash { get; set; }
        public DateTime FechaRegistro { get; set; }
        public bool Activo { get; set; }
        public string Rol { get; set; }
        public List<Pedido> Pedidos { get; set; }
    }
}
