using System.ComponentModel.DataAnnotations;

namespace DriverTrips.API.Models
{
    public class Rota
    {
        public int Id { get; set; }
        [Required]
        public string LocalPartida { get; set; } = string.Empty;
        [Required]
        public string LocalChegada { get; set; } = string.Empty;
        public decimal Distancia { get; set; }
        public TimeSpan DuracaoMedia { get; set; }
    }
}
