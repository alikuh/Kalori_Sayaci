using System.ComponentModel.DataAnnotations;

namespace Kalori_Sayaci.Models
{
    public class TarifMalzemesi
    {
        [Key]
        public int Id { get; set; }

        public int TarifId { get; set; }
        public Tarif Tarif { get; set; }

        public int BesinId { get; set; }
        public Besin Besin { get; set; }

        [Required]
        public double Miktar { get; set; } // Örn: 2 (Adet) veya 150 (Gram)
    }
}