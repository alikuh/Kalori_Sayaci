namespace Kalori_Sayaci.Models
{
    public class DashboardViewModel
    {
        // Kalori Verileri
        public double HedefKalori { get; set; }
        public double AlinanKalori { get; set; }
        public double KalanKalori => HedefKalori - AlinanKalori; // Otomatik hesaplanır

        // Makro Verileri (Gram cinsinden)
        public double HedefProtein { get; set; }
        public double AlinanProtein { get; set; }

        public double HedefKarbonhidrat { get; set; }
        public double AlinanKarbonhidrat { get; set; }

        public double HedefYag { get; set; }
        public double AlinanYag { get; set; }

        // O gün tüketilen yemeklerin listesi
        public List<GunlukKayit> BugununYemekleri { get; set; }
    }
}