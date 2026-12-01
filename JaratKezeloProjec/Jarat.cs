namespace JaratKezeloProject
{
    public class Jarat
    {
        string Jaratszam;
        string HonnanRepter;
        string HovaRepter;
        DateTime Indulas;
        int Keses;


        public Jarat(string jaratszam, string honnanRepter, string hovaRepter, DateTime indulas, int keses)
        {
            Jaratszam = jaratszam;
            HonnanRepter = honnanRepter;
            HovaRepter = hovaRepter;
            Indulas = indulas;
            Keses = keses;

        }

        public string Jaratszam1 { get => Jaratszam; set => Jaratszam = value; }
        public string HonnanRepter1 { get => HonnanRepter; set => HonnanRepter = value; }
        public string HovaRepter1 { get => HovaRepter; set => HovaRepter = value; }
        public DateTime Indulas1 { get => Indulas; set => Indulas = value; }
        public int Keses1 { get => Keses; set => Keses = value; }
    }
}
