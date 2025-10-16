// See https://aka.ms/new-console-template for more information

using System.ComponentModel.DataAnnotations.Schema;
using System.Dynamic;
using System.Runtime.CompilerServices;
using System.Xml;

//Console.WriteLine("""{ vare = "Solo", pris = 70.90 }""");

namespace brusautomat;

/* Console.WriteLine("""{ vare = "Solo", pris = 70.90 }""");

Brusautomat.GiMegBrus();
Varer.GiNoe(); */




/* int _kroner = Console.Read()!;

Console.WriteLine(_kroner); */
static class Brusautomat
{
    static double penger;
    public static void GiMegBrus()
    {
        //Console.WriteLine("");
        Varer.KlarerVareutvalg();

        String line;
        var sti = new Uri(@"./brusautomat/pseudokode.txt", UriKind.Relative);
        try
        {
            String? mappesti = Directory.GetCurrentDirectory();

            String? tekststi = sti + @"\Sample.txt";
            Console.WriteLine(tekststi);

            //Pass the file path and file name to the StreamReader constructor
            StreamReader sr = new(@"C:\Users\Jarand\Documents\Backend\brusautomat\utvalgsliste.txt");
            //Read the first line of text
            line = sr.ReadLine();
            //Continue to read until you reach end of file
            Console.WriteLine("Innhold i tekstfil:");
            while (line != null)
            {
                //write the line to console window
                Console.WriteLine(line);

                //Read the next line
                line = sr.ReadLine();
            }
            //close the file
            sr.Close();
        }
        catch (Exception e)
        {
            Console.WriteLine("Exception: " + e.Message);
        }
        finally
        {
            Console.WriteLine("Executing finally block.");
        }

        /* for (int i = 0; i < Varer.utvalgsListe.Length; i++)
        {
            string name = "num"+i;
            Console.WriteLine("Du befinner deg foran en brusautomat. ");
            static void LeggInn(string vare,double pris){
                Varer.Vare name = new();
            }
            
        } */

        Varer.Vare num3 = new() { vare = "Solo", pris = 70.90 };
        String vareinfo = """{ vare = "Solo", pris = 70.90 }""";
        Varer.Vare num4 = new() { vare = "Dr.Pepper", pris = 28.90 }/* { vare = "Dr.Pepper", pris = 28.90 } */;
        Varer.utvalgsListe[2] = num3;
    }

    public static double PengerPåBok(double saldo)
    {
        String? input;
        Console.WriteLine("Hva er saldoen.");
        input = Console.ReadLine()!;
        //Verdien er ugyldig om tallet er skrevet med punktum.
        double.TryParse(input, out double verdi);
        Console.WriteLine("verdi + saldo: " + (verdi + saldo));
        double output = verdi + saldo;
        Console.WriteLine("verdi + saldo: " + output);
        return output;
    }

    public static void Main()
    {
        Console.WriteLine("Main funksjonen.");
        //double penger = PengerPåBok(99.99);
        Brusautomat.penger = PengerPåBok(Brusautomat.penger);
        Console.WriteLine("kroner: " + Brusautomat.penger);
        GiMegBrus();
    }

}

static class Varer
{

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

    public static void KlarerVareutvalg()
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

