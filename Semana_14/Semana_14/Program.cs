using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana_14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string nom1, nom2;
            while (true)
            {
                Console.Write("Ingrese nombre 1: ");
                nom1 = Console.ReadLine().Trim();
                if (!string.IsNullOrWhiteSpace(nom1)) // Evalúa si hay espacios vacíos
                    break;
                else
                    Console.WriteLine("No se permiten vacíos.\n");
            }
            while (true)
            {
                Console.Write("Ingrese nombre 2: ");
                nom2 = Console.ReadLine().Trim();
                if (!string.IsNullOrWhiteSpace(nom2)) // Evalúa si hay espacios vacíos
                    break;
                else
                    Console.WriteLine("No se permiten vacíos.\n");
            }
            Console.ForegroundColor = ConsoleColor.DarkYellow; // Cambia el color del texto de la consola
            Console.WriteLine($"Cantidad de caracteres nombre 1: {nom1.Length}");
            Console.WriteLine($"Cantidad de caracteres nombre 2: {nom2.Length}");
            Console.WriteLine($"Nombre 1 en mayúsculas: {nom1.ToUpper()}");
            Console.WriteLine($"Nombre 2 en minúsculas: {nom2.ToLower()}");
            if (nom1.CompareTo(nom2) == 0)  // Compara dos cadenas. Si son iguales devuelve 0, caso contrario devuelve 1
                Console.WriteLine("Nombres iguales");
            else
                Console.WriteLine("Nombres son diferentes");

            Console.ForegroundColor = ConsoleColor.DarkBlue;

            if (nom1.Contains("an")) // Busca algún caracter o palabra en la variable
                Console.WriteLine("Sí existe 'an'");
            else
                Console.WriteLine("No existe 'an'");
            if (nom1.IndexOf("a") != -1) // Devuelve la primera posición del caracter. Devuelve -1 si no existe
                Console.WriteLine($"1° pos: {nom1.IndexOf("a")}");
            else
                Console.WriteLine("No existe 'a'");
            if (nom2.LastIndexOf("a") != -1)    // Devuelve la última posición del caracter. Devuelve -1 si no existe
                Console.WriteLine($"Última pos: {nom2.LastIndexOf("a")}");
            else
                Console.WriteLine("No existe 'a'");

            Console.WriteLine($"Insertando UPN: {nom1.Insert(0,"UPN")}"); // Devuelve una nueva cadena
            Console.ResetColor();
            Console.WriteLine($"Insertando SISTEMAS: {nom2.Insert(nom2.Length, "SISTEMAS")}");
            if (nom1.Length > 5)
                Console.WriteLine($"Eliminado desde 5° pos: {nom1.Remove(5)}"); // Devuelve una nueva cadena con el número caracteres borrados indicados
            else
                Console.WriteLine("Al menos debe tener 5 caracteres");

            Console.BackgroundColor = ConsoleColor.Green;   // Cambia el color del fondo en consola
            if (nom1.Contains("a"))
                Console.WriteLine($"Reemplazando 'a' por @: {nom1.Replace("a", "@")}");
            else
                Console.WriteLine("No existe 'a'");
            Console.ResetColor();

            if (nom1.Contains("a"))
            {
                Console.Write("División de partes: ");
                string[] partes = nom1.Split('a');  // Divide la cadena
                for(int i = 0; i < partes.Length; i++)
                    Console.Write($"{partes[i]} -> ");
            }
            else
                Console.WriteLine("No existe 'a'");

            if(nom1.Length > 4)
                Console.WriteLine($"\nSub cadena: {nom1.Substring(4)}");  // Inversa de Remove()
            else
                Console.WriteLine("Al menos debe de tener 4 caracteres");

            char[] now = nom1.ToCharArray();    // Convierte en un arreglo tipo char
            for (int i = 0; i < now.Length; i++)
                Console.WriteLine(nom1[i]);

            Console.Write("En reversa: ");
            for (int i = now.Length-1; i >= 0; i--)
                Console.Write(nom1[i]);

            Console.Write("\nOrdenado: ");
            Array.Sort(now);    // Ordena los elementos de la matriz
            for(int i = 0; i < now.Length; i++)
                Console.Write(now[i]);
        }
    }
}
