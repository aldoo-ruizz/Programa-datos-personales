using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace codigo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            persona obj = new persona();
            obj.obtenerdatos();
            obj.mostrardatos();
        }
        public class persona
        {
            public string nombre {get ;set;}
            public int edad {get ;set;}
            public double peso  { get; set; }
            public int adnacimiento { get; set; }
            //Constructor
            public persona() { }
            public void obtenerdatos() 
            {
                Console.WriteLine("Ingresa tu nombre: ");
                nombre=Console.ReadLine();
                Console.WriteLine("Ingresa tu edad: ");
                edad = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Ingresa tu peso: ");
                peso = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("Ingresa año de nacimiento: ");
                adnacimiento = Convert.ToInt32(Console.ReadLine());
            }
            public void mostrardatos()
            {
                Console.WriteLine($"Hola {nombre}, tienes {edad} años, naciste en {adnacimiento} y tu peso es de {peso} kg");
                
            }
        }

    }
}
