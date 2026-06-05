namespace Kalori_Sayaci.Models
{
    public class Kullanici 
    {
        public int Id { get; set; }
        public string Ad { get; set; }
        public string Email { get; set; }
        public string Sifre { get; set; }
        public int Yas { get; set; }
        public double Kilo { get; set; }
        public double Boy { get; set; }
        public string Cinsiyet { get; set; }
        public double? HedefKalori { get; set; }
        public double? HedefProtein { get; set; }
        public double? HedefKarbonhidrat { get; set; }
        public double? HedefYag { get; set; }
        public int GunBaslangicSaati { get; set; } = 0;
    }
}