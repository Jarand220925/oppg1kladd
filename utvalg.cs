
namespace brusautomat;

static class Utvalg
{

    //Hva en vare er.
    public struct Vare
    {
        public string vare;
        public double pris;
    };

    public struct Vare1(string vare, double pris)
    {
        public string vare;
        public double pris;
    };



    /* Multidimensjonal tabell (objekt?) som er kalt utvalgsListe, og lagrer strukturer kalt Vare.  */
    static public Vare[] utvalgsListe = new Vare[20];
    static Vare1[,] utvalgsListe1 = new Vare1[10, 10];

    public static void GiNoe()
    {
        Console.WriteLine("GiNoe:");
        Vare num1 = new();
        Vare num2 = new() { vare = "Grogg", pris = 50.99 };
        /* num2.pris = 29.90; */
        Vare1 num3 = new("hare", 22.34);

        num1.vare = "lutefisk-proteinshake";
        num1.pris = 299.90;
        utvalgsListe[0] = num1;
        utvalgsListe[1] = num2;
        double testdoub = 23.32;

        Console.WriteLine(/* ""+ */num1.pris);
        Console.WriteLine(/* ""+ */num1.vare);
        Console.WriteLine("utvalgsListe[0,0]: " + utvalgsListe[0].vare);
        /* Console.WriteLine("utvalgsListe.GetValue([0, 0]): " + utvalgsListe.GetValue([0, 0])); */
        Console.WriteLine("double testdoub: " + testdoub);

        Console.WriteLine("num3 vare og pris: " + num3.vare + " " + num3.pris);
        Console.WriteLine("num2 vare og pris: " + num2.vare + " " + num2.pris);
        Console.WriteLine("utvalgsListe[2]: " + utvalgsListe[2].vare + " " + utvalgsListe[2].pris);

    }

    public static void NesteT()
    {

    }

}