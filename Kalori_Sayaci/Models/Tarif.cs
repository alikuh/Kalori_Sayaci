using System.ComponentModel.DataAnnotations;

namespace Kalori_Sayaci.Models
{
    public class Tarif
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Ad { get; set; } // Örn: Menemen

        public int KullaniciId { get; set; }
        public Kullanici Kullanici { get; set; }

        public ICollection<TarifMalzemesi> Malzemeler { get; set; }
        public bool TekSeferlikMi { get; set; } = false;

        public double ToplamKalori
        {
            get
            {
                if (Malzemeler == null) return 0;

                double toplam = 0;
                foreach (var m in Malzemeler)
                {
                    if (m.Besin != null)
                    {
                        // Birim Adet ise miktar ile çarp, değilse (gram/ml) 100'e bölüp çarp
                        double carpan = m.Besin.Birim == OlcumBirimi.Adet ? m.Miktar : (m.Miktar / 100);
                        toplam += m.Besin.Kalori * carpan;
                    }
                }
                return Math.Round(toplam);
            }
        }
    }
}