using _4JLSC_MauricioOsorio_04;
using System.Formats.Asn1;

internal class App
{

    public static int MenuOpciones()
    {
        Console.WriteLine("1) Cuadrilatero");
        Console.WriteLine("2) Circulo");
        Console.WriteLine("3) Triangulo");
        Console.WriteLine("4) Salir");
        Console.Write("Elige una opcion: ");
        int opcion = int.Parse(Console.ReadLine());

        return opcion;

    }

    public static string asignarValores(string mensaje, double valor)
    {
        string cadena = "Descripcion: " + mensaje + "\nArea = " + valor;
        return cadena;
    }
    static void Main(string[] args)
    {
        bool bandera = true;
        while (bandera)
        {
            int opcion = MenuOpciones();
            Console.Clear();
            switch (opcion)
            {
                case 1:
                    Console.WriteLine(" == Informacion del cuadrilatero ==");
                    Console.Write("Base del cuadrilatero: ");
                    if (!double.TryParse(Console.ReadLine(), out double baseCuadrilatero))
                    {
                        Console.WriteLine("Valor invalido");
                        return;
                    }
                    Console.Write("Altura del cuadrilatero: ");
                    if (!double.TryParse(Console.ReadLine(), out double alturaCuadrilatero))
                    {
                        Console.WriteLine("Valor invalido");
                        return;
                    }

                    Cuadrilatero cuadrilatero = new Cuadrilatero(alturaCuadrilatero, baseCuadrilatero);
                    Console.WriteLine(asignarValores(cuadrilatero.Descripcion(), cuadrilatero.Area()));


                    break;

                case 2:
                    Console.WriteLine(" == Informacion del circulo ==");
                    Console.Write("Radio del circulo: ");
                    if (!double.TryParse(Console.ReadLine(), out double radio))
                    {
                        Console.WriteLine("Valor invalido");
                        return;
                    }

                    Circulo circulo = new Circulo(radio);
                    Console.WriteLine(asignarValores(circulo.Descripcion(), circulo.Area()));
                    break;
                case 3:

                    Console.WriteLine(" == Informacion del triangulo ==");
                    Console.Write("Base del triangulo: ");
                    if (!double.TryParse(Console.ReadLine(), out double baseTriangulo))
                    {
                        Console.WriteLine("Valor invalido");
                        return;
                    }
                    Console.Write("Altura del triangulo: ");
                    if (!double.TryParse(Console.ReadLine(), out double alturaTriangulo))
                    {
                        Console.WriteLine("Valor invalido");
                        return;
                    }

                    Triangulo triangulo = new Triangulo(alturaTriangulo, baseTriangulo);
                    Console.WriteLine(asignarValores(triangulo.Descripcion(), triangulo.Area()));
                    break;

                case 4:
                    bandera = false;
                    Console.WriteLine("Saliendo del programa");
                    break;
                default:
                    Console.WriteLine("Esa opcion no existe");
                    break;
            }
            Console.WriteLine("Presiona una tecla para continuar...");
            Console.ReadKey();
            Console.Clear();

        }
    }
}

