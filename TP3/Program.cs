using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace TP3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1.Ecrivez un programme C# pour stocker des éléments dans un tableau et l'imprimer.


            void ex1()
            {
                Console.WriteLine("how many elements you want to store?");
                int n = int.Parse(Console.ReadLine());

                String[] tab1 = new String[n];

                for (int i = 0; i < n; i++)
                {
                    Console.WriteLine("Write the element " + (i+1));
                    tab1[i] = Console.ReadLine();
                }

                    Console.WriteLine("The elements are :");
                for (int i = 0; i < n; i++)
                {
                    Console.WriteLine(tab1[i]);
                }
            }

            // Exection of ex1
            ex1();


            //2. Ecrivez un programme C# pour trier une liste d'éléments en ordre croisant et décroisant
            //(même remarque pour les caractères), puis affichez le max et le min.

            void ex2(int n)
            {
                int[] tab2 = new int[n];

                for (int i = 0; i < n; i++)
                {
                    Console.WriteLine("Write a Number " + (i + 1));
                    tab2[i] = int.Parse(Console.ReadLine());
                }

                Array.Sort(tab2);                         
                Console.WriteLine("Ascendant :");
                for (int i = 0; i < n; i++)
                    Console.WriteLine(tab2[i]);

                Array.Reverse(tab2);                       
                Console.WriteLine("Descendant :");
                for (int i = 0; i < n; i++)
                    Console.WriteLine(tab2[i]);

                Console.WriteLine("Max : " + tab2[0]);     // Max is the first after reverse
                Console.WriteLine("Min : " + tab2[n - 1]); 

            }


            // Exection of ex2
            ex2(5);


            //3. Ecrivez un programme C# qui stocke des entiers entre 5 et 25 d’une façon aléatoire
            //dans un tableau d’une taille précise par l’éditeur.


            void ex3()
            {
                Console.WriteLine("how many numbers you want to store?");
                int n = int.Parse(Console.ReadLine());

                int[] tab3 = new int[n];

                Random rnd = new Random(); 

                for (int i = 0; i < n; i++)
                {
                    tab3[i] = rnd.Next(5, 26); // give a number between 5 and 25 (26 excluded)

                }

                Console.Write("The numbers are :");

                for (int i = 0; i < n; i++)
                {
                    Console.Write(tab3[i] + " ");
                }

            }

            // Exection of ex3
            ex3();


            void ex4(int l, int c)
            {
                String[,] tab4 = new String[l, c];
                Random rnd = new Random();

                // Filling the Array 
                for (int i = 0; i < l; i++)
                    for (int j = 0; j < c; j++)
                        tab4[i, j] = ((char)rnd.Next('a', 'z' + 1)).ToString();

                // Showing the original Array
                Console.WriteLine("Original :");
                for (int i = 0; i < l; i++)
                {
                    for (int j = 0; j < c; j++)
                        Console.Write(tab4[i, j] + " ");
                    Console.WriteLine();
                }

                // Rotating Left
                String[,] rotArrLeft = new String[c, l];
                for (int i = 0; i < c; i++)
                    for (int j = 0; j < l; j++)
                        // We take the last char of the line -i and we put it in the curent line of the
                        //Rotated Array
                        rotArrLeft[i, j] = tab4[j, c - 1 - i];

                // Showing the Rotated Array to the left
                Console.WriteLine("Rotated Array to the Left :");
                for (int i = 0; i < c; i++)
                {
                    for (int j = 0; j < l; j++)
                        Console.Write(rotArrLeft[i, j] + " ");
                    Console.WriteLine();
                }

                // Rotating Right
                String[,] rotArrRight = new String[c, l];
                for (int i = 0; i < c; i++)
                    for (int j = 0; j < l; j++)
                        // We take the last char of the column -j and we put it in the curent line of the
                        //Rotated Array
                        rotArrRight[i, j] = tab4[l-1-j, i];

                // Showing the Rotated Array to the Right
                Console.WriteLine("Rotated Array to the Right :");
                for (int i = 0; i < c; i++)
                {
                    for (int j = 0; j < l; j++)
                        Console.Write(rotArrRight[i, j] + " ");
                    Console.WriteLine();
                }
            }

            // Exection of ex4
            ex4(3, 4);


            //Ecrivez un programme C# qui mets dans un tableau des tableaux les caractères d’une
            //chaine entrée au clavier ainsi de suite jusqu'à une condition d'arrêt rencontrée.
            void ex56()
            {
                // Create an Array of Arrays with a number of possible Arrays (5)
                String[][] tab5 = new String[5][];

                for (int count = 0; count < 5; count++)
                {

                    Console.WriteLine("Enter a string :");
                    String input = Console.ReadLine();

                    // The Condition to break
                    if (input == "stop") break;

                    tab5[count] = new String[input.Length];
                    for (int i = 0; i < input.Length; i++)
                        // Breaking the input into chars converting them to Strings and Storing them inside
                        //the current Array
                        tab5[count][i] = input[i].ToString();
                }

                // Showing the Result
                for (int i = 0; i < 5; i++)
                {
                    Console.Write("String " + (i + 1) + " : ");
                    for (int j = 0; j < tab5[i].Length; j++)
                        Console.Write(tab5[i][j] + " ");
                    Console.WriteLine();
                }


                //Ecrivez un programme C# qui cherche dans le tableau précèdent un élément et affiche
                //son emplacement exact s’il se trouve.

                Console.WriteLine("What s the Element you re searching for : (only one(first) letter will be taken)");
                String let = Console.ReadLine();

                int line = 0;
                int col = 0;

                foreach (String[] s in tab5)
                {
                    col = Array.IndexOf(s, let[0].ToString());

                    if (col == -1) line++;
                    else break;

                }

                if (col != -1)
                {
                    Console.WriteLine("The Element exist in the index : ["+ line +"]["+ col+ "]");
                }
                else
                {
                    Console.WriteLine("The Element doesn t exist");
                }

                Console.ReadLine();
            }

            // Execution of ex56()
            ex56();



        }
    }
}
