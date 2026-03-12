using System;
using System.Runtime.InteropServices;

namespace TP2
{
    internal class Program
    {

        void somme()
        {
            Console.WriteLine("Entrer le Premier Nombre: ");
            String a = Console.ReadLine();

            Console.WriteLine("Entrer le Deuxieme Nombre: ");
            String b = Console.ReadLine();

            try
            {
                float c = float.Parse(a) + float.Parse(b);
                Console.WriteLine("La Somme est: " + c);
                Console.ReadLine();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
            }

            ;
        }

        void division()
        {
            Console.WriteLine("Entrer le Premier Nombre: ");
            String a = Console.ReadLine();

            Console.WriteLine("Entrer le Deuxieme Nombre: ");
            String b = Console.ReadLine();

            try
            {
                float c = float.Parse(a) / float.Parse(b);
                Console.WriteLine("La Division est: " + c);
                Console.ReadLine();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
            }

            ;
        }


        void permutation()
        {
            Console.WriteLine("Entrer la Valeur du a: ");
            String a = Console.ReadLine();

            Console.WriteLine("Entrer la Valeur du b: ");
            String b = Console.ReadLine();

            try
            { 
                (a,b) = (b,a);

                Console.WriteLine("La valeur de a devient : " + a + "\nLa valeur de b devient : " + b);
                Console.ReadLine() ;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
            }

           ;
        }

        void triangle()
        {
            
            Console.WriteLine("Entrer le Nombre a utiliser : ");
            String nombre = Console.ReadLine();

            Console.WriteLine("Entrer la Largeur du Triangle : ");
            String largeur = Console.ReadLine();

            try
            {
                for (int i = 1; i <= int.Parse(largeur); i++)
                {
                    for (int j = 1; j <= i; j++)
                    {
                        Console.Write(nombre);
                    }
                    Console.WriteLine();
                }

                Console.ReadLine();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
            }
            
        }

        void conversionBinaire()
        {
            Console.WriteLine("Entrer un Nombre Decimal : ");
            String nbr = Console.ReadLine();

            try
            {
                int nombre = int.Parse(nbr);
                String binaire = "";

                while (nombre > 0)
                {
                    int reste = nombre % 2;
                    binaire = reste + binaire;
                    nombre = nombre / 2;
                }

                Console.WriteLine("L Equivalent Binaire est : " + binaire);
                Console.ReadLine();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
            }
        }

        static void Main(string[] args)
        {
            Program program = new Program();


            Console.WriteLine("Programme de Somme: ");

            program.somme();

            Console.WriteLine("Programme de Division: ");

            program.division();

            Console.WriteLine("Programme de Permutation: ");

            program.permutation();

            Console.WriteLine("Creation de Triangle: ");

            program.triangle();

            Console.WriteLine("Convertion Binaire: ");

            program.conversionBinaire();





        }
    }
}
