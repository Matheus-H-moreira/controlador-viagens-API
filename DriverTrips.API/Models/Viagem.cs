using System.ComponentModel.DataAnnotations;

namespace DriverTrips.API.Models
{
    public class Viagem
    {
        public int Id { get; set; }
        public DateOnly Data { get; set; }
        public int RotaId { get; set; }
        public TimeSpan Duracao { get; set; }
        public int MotoristaId { get; set; }
        
        public Rota Rota { get; set; }
        public Motorista Moto { get; set; }
    }
}
