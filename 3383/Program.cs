using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3383
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Cuántos números quieres en el arreglo?: ");
            int n = int.Parse(Console.ReadLine());

            int[] numeros = new int[n];
            Random rnd = new Random();

            for (int i = 0; i < n; i++)
            {
                numeros[i] = rnd.Next(1, 100); 
            }

            Console.WriteLine("Arreglo: ");
            MostrarArreglo(numeros);

            int opcion;
            do
            {
                Console.WriteLine("=== MENÚ DE OPCIONES ===");
                Console.WriteLine("1. Elevar los elementos a una potencia");
                Console.WriteLine("2. Modificar un valor en una posición");
                Console.WriteLine("3. Mostrar valores en orden inverso (burbuja)");
                Console.WriteLine("0. Salir");
                Console.Write("Elige una opción: ");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        ElevarPotencia(numeros);
                        break;

                    case 2:
                        ModificarValor(numeros);
                        break;

                    case 3:
                        OrdenarInversoBurbuja(numeros);
                        break;

                    case 0:
                        Console.WriteLine("Programa finalizado.");
                        break;

                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }

            } while (opcion != 0);
        }

        static void MostrarArreglo(int[] arreglo)
        {
            for (int i = 0; i < arreglo.Length; i++)
            {
                Console.Write(arreglo[i] + " ");
            }
            Console.WriteLine();
        }

        static void ElevarPotencia(int[] arreglo)
        {
            Console.Write("Ingresa la potencia: ");
            int potencia = int.Parse(Console.ReadLine());

            Console.WriteLine("Elementos elevados a la potencia : " , potencia);


            for (int i = 0; i < arreglo.Length; i++)
            {
                int resultado = 1;

                for (int j = 0; j < potencia; j++)
                {
                    resultado = resultado * arreglo[i];
                }

                Console.Write(resultado + " ");
            }

            Console.WriteLine();
        }

        static void ModificarValor(int[] arreglo)
        {
            Console.Write("Ingresa la posición a modificar: ");
            int pos = int.Parse(Console.ReadLine());

            if (pos >= 0 && pos < arreglo.Length)
            {
   
                Console.Write("Ingresa el nuevo valor: ");
                arreglo[pos] = int.Parse(Console.ReadLine());

                Console.WriteLine("Arreglo actualizado:");
                MostrarArreglo(arreglo);
            }
            else
            {
                Console.WriteLine("Posición no válida.");
            }
        }

        static void OrdenarInversoBurbuja(int[] arreglo)
        {
            int n = arreglo.Length;

            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (arreglo[j] < arreglo[j + 1])
                    {
                        int temp = arreglo[j];
                        arreglo[j] = arreglo[j + 1];
                        arreglo[j + 1] = temp;
                    }
                }
            }

            Console.WriteLine("Arreglo ordenado en orden inverso:");
            MostrarArreglo(arreglo);
        }
    }
}
