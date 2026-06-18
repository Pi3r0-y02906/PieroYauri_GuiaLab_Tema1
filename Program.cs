using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PieroYauri_GuiaLab_Tema1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese su nombre para revelar mensaje: ");
            string nombre = Console.ReadLine();

            if (nombre == "Isaias")
            {
                Console.WriteLine("Prohibido su acceso, solo alumnos");
            }
            else
            {
                Console.WriteLine("Bienvenidos compañeros al Lab_01");
            }
        }
    }
}
