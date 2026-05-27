using System;
using System.Collections.Generic;

class Estudiante
{
    public string Nombre { get; set; }
    public string Apellido { get; set; }
    public double Nota1 { get; set; }
    public double Nota2 { get; set; }
    public double Nota3 { get; set; }
    public double Nota4 { get; set; }

    public double Promedio => (Nota1 + Nota2 + Nota3 + Nota4) / 4;

    public string Literal
    {
        get
        {
            double prom = Promedio;
            if (prom >= 90) return "A";
            if (prom >= 80) return "B";
            if (prom >= 70) return "C";
            return "F";
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        var estudiantes = new List<Estudiante>();

        Console.Write("Cuantos estudiantes desea registrar? ");
        int cantidad = int.Parse(Console.ReadLine());

        for (int i = 0; i < cantidad; i++)
        {
            Console.WriteLine($"\nEstudiante {i + 1}:");
            var est = new Estudiante();

            Console.Write("Nombre   : ");
            est.Nombre = Console.ReadLine();

            Console.Write("Apellido : ");
            est.Apellido = Console.ReadLine();

            Console.Write("Nota 1   : ");
            est.Nota1 = double.Parse(Console.ReadLine());

            Console.Write("Nota 2   : ");
            est.Nota2 = double.Parse(Console.ReadLine());

            Console.Write("Nota 3   : ");
            est.Nota3 = double.Parse(Console.ReadLine());

            Console.Write("Nota 4   : ");
            est.Nota4 = double.Parse(Console.ReadLine());

            estudiantes.Add(est);
        }

        MostrarReporte(estudiantes);
    }

    static void MostrarReporte(List<Estudiante> estudiantes)
    {
        string sep = new string('=', 75);

        Console.WriteLine();
        Console.WriteLine("              Colegio Dios es Bueno");
        Console.WriteLine("           Calificaciones del Cuatrimestre");
        Console.WriteLine(sep);
        Console.WriteLine(
            $"{"Nombre",-15} {"Apellido",-15} {"Nota1",5} {"Nota2",5} {"Nota3",5} {"Nota4",5} {"Promedio",9} {"Literal",7}"
        );
        Console.WriteLine(sep);

        foreach (var e in estudiantes)
        {
            Console.WriteLine(
                $"{e.Nombre,-15} {e.Apellido,-15} {e.Nota1,5} {e.Nota2,5} {e.Nota3,5} {e.Nota4,5} {e.Promedio,9:F2} {e.Literal,7}"
            );
        }

        Console.WriteLine(sep);
        Console.WriteLine();
        Console.WriteLine("Escala de literales:");
        Console.WriteLine("  A = Promedio >= 90");
        Console.WriteLine("  B = Promedio >= 80");
        Console.WriteLine("  C = Promedio >= 70");
        Console.WriteLine("  F = Promedio <  70");
    }
}
