using System.ComponentModel.DataAnnotations;

namespace Kalori_Sayaci.Models
{
    public class GunlukKayit
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public DateTime TuketimTarihi { get; set; }

        [Required]
        [StringLength(50)]
        public string OgunTipi { get; set; } 

        public int KullaniciId { get; set; }
        public Kullanici Kullanici { get; set; }

        // Sadece tek bir Besin yendiyse burası dolar
        public int? BesinId { get; set; }
        public Besin Besin { get; set; }

        // Oluşturulan bir Tarif yendiyse burası dolar
        public int? TarifId { get; set; }
        public Tarif Tarif { get; set; }

        public double TuketilenMiktar { get; set; }
    }
}