using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_T3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.BackgroundColor = ConsoleColor.Yellow;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.WriteLine("SISTEMAS CONTRA INCENDIENDO ");
            Console.BackgroundColor = ConsoleColor.Black;
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Verificacion de problemas");
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine();
            Random r = new Random();
            Console.BackgroundColor = ConsoleColor.Gray;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.WriteLine("***Empresa LUNATSELDER***");
            Console.WriteLine();
            Console.BackgroundColor = ConsoleColor.Black;
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("++++++++++++++++++++++++++");
            Console.WriteLine("ÁREA DE TRATAMIENTO DE GAS");
            Console.WriteLine("++++++++++++++++++++++++++");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("Sensor 1");
            sensores(r);
            Console.WriteLine("\n");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Sensor 2");
            sensores(r);
            Console.WriteLine("\n");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("-------");
            Console.WriteLine("ALMACEN");
            Console.WriteLine("-------");
            Console.WriteLine();
            Console.WriteLine("Sensor 1");
            sensores(r);
            Console.WriteLine("\n");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Sensor 2");
            sensores(r);
            Console.ReadKey();



        }
        static void sensores(Random r)
        {
            int humo = r.Next(0, 100);
            int temp = r.Next(57, 91);

            if (humo > 0 && temp > 57)
            {

                if (humo > 0 && humo <= 25)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Sensor detecta un nivel bajo de humo en el ambiente.");
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Se detecta un porcentaje de humo del:" + humo + " %.");
                }
                else if (humo > 26 && humo <= 50)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Sensor detecta un nivel moderado de humo en el ambiente.");
                    Console.WriteLine("Se detecta un porcentaje de humo del:" + humo + " %.");
                    Console.WriteLine("Temperatura en aumento, realice una revisión del sector.");
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine(" " + " " + "Sistema de ventilación activado.");
                    Console.ForegroundColor = ConsoleColor.White;
                }
                else if (humo > 51 && humo <= 75)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Sensor detecta un nivel alto de humo en el ambiente.");
                    Console.WriteLine("Se detecta un porcentaje de humo del:" + humo + " %.");
                    Console.WriteLine("Temperatura en aumento, realice una revisión del sector.");
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine("Detenga operaciones y comience a evacuar al personal del lugar.");
                    Console.WriteLine(" " + " " + "Sistema de ventilación activado a máxima potencia");
                    Console.ForegroundColor = ConsoleColor.White;
                }
                else
                {
                    Console.BackgroundColor = ConsoleColor.Red;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine("Sensor detecta un nivel extremo de humo en el ambiente.");
                    Console.BackgroundColor = ConsoleColor.Black;
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    Console.WriteLine("Se detecta un porcentaje de humo del:" + humo + " %.");
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine("Detenga operaciones y comience a evacuar al personal del lugar.");
                    Console.WriteLine(" " + " " + "Sistema de ventilación activado a máxima potencia");
                    Console.WriteLine("LLAMANDO A LOS BOMBEROS");
                    Console.ForegroundColor = ConsoleColor.White;
                }
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("No se encontraron problemas, todo funcionando correctamente.");
            }
        }

    }
}

