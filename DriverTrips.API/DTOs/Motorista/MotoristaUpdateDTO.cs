using System.ComponentModel.DataAnnotations;

namespace DriverTrips.API.DTOs.Motorista
{
    public class MotoristaUpdateDTO
    {
        public string Nome { get; set; }
        [EmailAddress]
        public string Email { get; set; }
    }
}
