using System;

namespace and_or
{
    class Program
    {
        static void Main(string[] args)
        {
            //Switch
            //el switch en lugar de tener una condicion logica
            //lo que va a tener es una variable a evaluar

            char letra;

            Console.WriteLine("Ingrese una letra: ");
            letra = Console.ReadKey().KeyChar;
            Console.WriteLine(); // Para saltar a la siguiente línea

            switch (letra)
            {
                //en el switch tenemos diferentes casos, cada uno finalizando con un break.
                case 'a':
                    Console.WriteLine("La letra es una a");
                    if (letra == 'a')
                    {
                        Console.WriteLine("La letra es una vocal");
                    }   
                    break;

                case 'b':
                    Console.WriteLine("La letra es una b");
                    if (letra == 'b')
                    {
                        Console.WriteLine("La letra es una consonante");
                    }   
                    break;

                case 'c':
                    Console.WriteLine("La letra es una c");
                    if (letra == 'c')
                    {
                        Console.WriteLine("La letra es una consonante");
                    }   
                    break;

                case 'd':
                    Console.WriteLine("La letra es una d");
                    if (letra == 'd')
                    {
                        Console.WriteLine("La letra es una consonante");
                    }   
                    break;

                case 'e':
                    Console.WriteLine("La letra es una e");
                    if (letra == 'e')
                    {
                        Console.WriteLine("La letra es una vocal");
                    }
                    break;  
                
                default:
                    Console.WriteLine("La letra no es una a, b, c, d o e");
                    if (char.IsLetter(letra))
                    {
                        Console.WriteLine("La letra es una consonante");
                    }
                    else
                    {
                        Console.WriteLine("El caracter ingresado no es una letra");
                    }
                    break;
            }

        }
    }

}