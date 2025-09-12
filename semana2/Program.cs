using System;



using System.Collections.Generic;



using System.Linq;



using System.Text;



using System.Threading.Tasks;







namespace Ejercicio01



{



    internal class Program



    {



        static void Main(string[] args)



        {







            ejer4();

            ejer5();



            Console.ReadKey(); //realizando detenimiento de consola



        }



        static void ejer1()



        {



            string nombre, carrera;



            Console.Write("Ingresa tu nombre: ");



            nombre = Console.ReadLine();



            Console.Write("Ingresa tu carrera: ");



            carrera = Console.ReadLine();







            Console.WriteLine($"\n{nombre}, bienvenido al curso de FA de {carrera}.");



            //Console.WriteLine("Bienvenido "+nombre+" a la hermosa carrera de "+carrera);



            Console.ReadKey();







        }







        static void ejer2()



        {



            Console.WriteLine("\"Henry\"");



        }







        static void ejer3()



        {



            Console.Write("Ingrese x: ");



            int x = int.Parse(Console.ReadLine());







            Console.Write("Ingrese y: ");



            int y = Convert.ToInt32(Console.ReadLine());







            int sum = x + y;



            double div = (double)x / (double)y;







            Console.WriteLine("Suma: " + sum);



            Console.WriteLine("Resta: " + (x - y));



            Console.WriteLine("Multiplicacion: " + (x * y));



            Console.WriteLine("Division: " + div.ToString("F2"));



        }







        static void ejer4()



        {



            Console.Write("Ingrese un numero decimal :");



            double num = double.Parse(Console.ReadLine());







            double raiz2 = Math.Sqrt(num);



            int redo = (int)Math.Round(num, 2);



            double cubo = Math.Pow(num, 3);



            double raiz3 = Math.Pow(num, 1 / 3);



            Console.WriteLine("Raiz2: + raiz2)");



            Console.WriteLine("redondeado:" + redo);



            Console.WriteLine("Al cubo:" + cubo);



            Console.WriteLine("Raiz3:" + raiz3);













        }

        static void ejer5()

        {

            Console.Write("Ingrese su nombre: ");

            string num = Console.ReadLine();


            double deci = double.Parse(num);
            int entero = (int)Math.Round(deci);




            Console.WriteLine("Resto:" + entero % 2);

            Console.WriteLine("divi 3: " + deci / 3);

        }











    }



}