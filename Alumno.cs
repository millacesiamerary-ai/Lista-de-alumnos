
// LISTA DE ALUMNOS POR: CESIA GAMEZ - 20231900212

using System;
using System.Collections.Generic;

class Alumno
{
    public string Nombre { get; set; }
    public string Apellido { get; set; }
    public DateOnly FechaNacimiento { get; set; }
    public double Nota { get; set; }

    public Alumno(string nombre, string apellido, DateOnly fechaNacimiento, double nota)
    {
        Nombre = nombre;
        Apellido = apellido;
        FechaNacimiento = fechaNacimiento;
        Nota = nota;
    }

    public void MostrarInfo()
    {
        Console.WriteLine($"Nombre: {Nombre} {Apellido} | Nacimiento: {FechaNacimiento} | Nota: {Nota}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine(" LISTA DE ALUMNOS POR CESIA GAMEZ - 20231900212");


        //Listado de los 8 alumnos 

        List<Alumno> alumnos = new List<Alumno>();

        alumnos.Add(new Alumno("Cesia", "Gamez", new DateOnly(2004, 8, 30), 9.5));
        alumnos.Add(new Alumno("María", "López", new DateOnly(2000, 7, 22), 9.0));
        alumnos.Add(new Alumno("Juan", "García", new DateOnly(2001, 3, 15), 7.0));
        alumnos.Add(new Alumno("Sofía", "Martínez", new DateOnly(1999, 11, 5), 6.5));
        alumnos.Add(new Alumno("Andrés", "Pérez", new DateOnly(2002, 1, 30), 10.0));
        alumnos.Add(new Alumno("Valentina", "López", new DateOnly(2000, 7, 22), 8.0));
        alumnos.Add(new Alumno("Diego", "Ramírez", new DateOnly(2001, 6, 18), 5.5));
        alumnos.Add(new Alumno("Camila", "Torres", new DateOnly(2003, 9, 10), 9.5));


       //Filtro por apellido

        string apellidoBuscado = "Gamez";
        Console.WriteLine($"\n Alumnos con apellido '{apellidoBuscado}':");

        foreach (Alumno a in alumnos)
        {
            if (a.Apellido == apellidoBuscado)
            {
                a.MostrarInfo();
            }
        }

       // Filtro por fecha de nacimiento

        DateOnly fechaBuscada = new DateOnly(2004, 8, 30);
        Console.WriteLine($"\n Alumnos nacidos el {fechaBuscada}:");

        foreach (Alumno a in alumnos)
        {
            if (a.FechaNacimiento == fechaBuscada)
            {
                a.MostrarInfo();
            }
        }

       // Filtro por nota 

        double notaMinima = 9.5;
        Console.WriteLine($"\n Alumnos con nota mayor o igual a {notaMinima}:");

        foreach (Alumno a in alumnos)
        {
            if (a.Nota >= notaMinima)
            {
                a.MostrarInfo();
            }
        }

     // Promedio de notas 

        double sumaNotas = 0;

        foreach (Alumno a in alumnos)
        {
            sumaNotas = sumaNotas + a.Nota;
        }

        double promedio = sumaNotas / alumnos.Count;
        Console.WriteLine($"\n Promedio de notas de la clase: {promedio:F2}");
    }
}