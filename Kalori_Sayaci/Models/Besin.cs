namespace Kalori_Sayaci.Models
{
    public class Besin 
    {
        public int Id { get; set; }
        public string Ad { get; set; }
        public OlcumBirimi Birim { get; set; }
        public double Kalori { get; set; }
        public double Protein { get; set; }
        public double Karbonhidrat { get; set; }
        public double Yag { get; set; }
        public int? KullaniciId { get; set; }
    }
}