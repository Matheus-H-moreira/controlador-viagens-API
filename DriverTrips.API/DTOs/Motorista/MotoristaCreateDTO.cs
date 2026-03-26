using System.ComponentModel.DataAnnotations;

namespace DriverTrips.API.DTOs.Motorista
{
    public class MotoristaCreateDTO
    {
        [Required]
        public string Nome { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}
