using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace matricesNataren
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Suma de matrices 3x3 hecho por mi";
            //Suma de matrices 3x3

            int[,] Matriz1 = new int[3, 3];
            int[,] Matriz2 = new int[3, 3];
            int[,] Matriz3 = new int[3, 3];

            Console.Write("Matriz N°1");
            Console.Write("\n");
            //Matriz 1
            for (int i = 0; i < 3; i++) {

                for (int j = 0; j < 3; j++) {

                    Console.WriteLine($"Ingrese el elemento [{i},{j}]");
                    Matriz1[i, j] = int.Parse(Console.ReadLine());
                
                }
            
            }
            Console.Clear();
            Console.WriteLine("Matriz N°2");
            //Matriz 2

            for (int i = 0; i < 3; i++) {

                for (int j = 0; j < 3; j++) {

                    Console.WriteLine($"Ingrese el Elemento [{i},{j}]");
                    Matriz2[i, j] = int.Parse(Console.ReadLine());
                }


            }

            for (int i = 0; i < 3; i++) {

                for (int j = 0; j < 3; j++)
                {
                    Matriz3[i,j] = Matriz1[i,j] + Matriz2[i,j]; 
                }
            }

            Console.Clear();
            Console.WriteLine("La suma de la matrices 1 y 2 es :");
            MostrarMatrices(Matriz3);
            Console.ReadKey();


        }

        static void MostrarMatrices(int[,] Matriz3) {

            for (int i = 0; i < 3; i++) {

                Console.Write("\n");

                for (int j = 0; j < 3; j++) {

                    Console.Write($"\t {Matriz3[i,j]}");
                }
            }
        }
    }
}
