using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Imc.console
{
    internal class Program
    {
        private static double peso = 0;
        private static double altura = 0;
        public static void IMC_dat()
        {
            while (true)
            {
                Console.WriteLine("Ingrese su peso en kilogramos:");
                peso = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("Ingrese su altura en metros");
                altura = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("su altura y su peso son correctos?, si son correctos ingrese 1, si no presione 2");
                Console.WriteLine("Peso:" + peso + " Altura:" + altura);
                int decidir = Convert.ToInt32(Console.ReadLine());
                if (decidir == 1)
                {
                    Console.WriteLine();
                    break;
                }
                else
                {
                    continue;
                }
            }
        }

        public static void IMC()
        {
            if (peso <= 0 && altura <= 0) { Console.WriteLine("datos ingresados no correctos,"); }
            else { }
            double Imc = peso /(altura*altura);
            Console.WriteLine("su peso es de "+peso+" y su Altura de "+altura+" por lo tanto su Imc es:"+Imc);
            
            if (Imc <16)
            {
                Console.WriteLine("Su Imc indica: desnutrición severa");
                Console.WriteLine();
            }
            else if (Imc >= 16 && Imc <= 18.4)
            {
                Console.WriteLine("Su Imc indica: desnutricion moderada");
                Console.WriteLine();
            }
            else if (Imc >= 18.5 && Imc <= 22)
            {
                Console.WriteLine("Su Imc indica: bajo en peso");
                Console.WriteLine();
            }
            else if (Imc > 22 && Imc <= 24.9) {
                Console.WriteLine("Su Imc indica: peso normal");
                Console.WriteLine();
            }
            else if (Imc >= 25 && Imc <= 29.9)
            {
                Console.WriteLine("Su Imc indica: sobrepeso");
                Console.WriteLine();
            }
            else if (Imc >= 30 && Imc <= 34.9)
            {
                Console.WriteLine("Su Imc indica: Obesidad tipo 1");
                Console.WriteLine();
            }
            else if (Imc >= 35 && Imc <= 39.9)
            {
                Console.WriteLine("Su Imc indica: Obesidad tipo 2");
                Console.WriteLine();
            }
            else if (Imc >=40)
            {
                Console.WriteLine("Su Imc indica: Obesidad tipo 3");
                Console.WriteLine();
            }

        }

        static void Main(string[] args)
        {
            Console.WriteLine("hola");
            while (true)
            {
                Console.WriteLine("Menu de IMC");
                Console.WriteLine("Ingrese 1 para insertar sus valores, 2 para ver su IMC,y 3 para salir del programa");
                int decidir = Convert.ToInt32(Console.ReadLine());
                if (decidir == 1)
                {
                    IMC_dat();
                }
                else if (decidir==2)
                {
                    IMC();
                }
                else if (decidir == 3)
                {
                    break ;
                }

                else if (decidir > 1 && decidir > 3) {
                    continue;
                }
            }

             
        }
             
    }
}
