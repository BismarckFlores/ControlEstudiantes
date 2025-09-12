using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Threading;

namespace ControlEstudiantes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Estudiante> estudiantes = new List<Estudiante>();
            bool programaCorriendo = true;

            while (programaCorriendo)
            {
                Console.Clear();
                Console.WriteLine("-----Control de Estudiantes-----");
                Console.WriteLine("Seleccione una acción:");
                Console.WriteLine("1. Agregar estudiante");
                Console.WriteLine("2. Mostrar estudiantes");
                Console.WriteLine("3. Agregar nota a estudiante");
                Console.WriteLine("4. Mostrar estudiantes aprobados");
                Console.WriteLine("5. Mostrar estudiantes reprobados");
                Console.WriteLine("6. Salir");

                int opcion;
                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Ingrese un número válido.");
                    Thread.Sleep(1000);
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        AgregarEstudiante(estudiantes);
                        break;
                    case 2:
                        if (estudiantes.Count != 0)
                        {
                            MostrarEstudiantesRegistrados(estudiantes);
                        } else
                        {
                            Console.Clear();
                            Console.WriteLine("No hay estudiantes registrados. Presione enter para regresar al menú.");
                            Console.ReadKey();
                        }
                            break;
                    case 3:
                        AgregarNotaAEstudiante(estudiantes);
                        break;
                    case 4:
                        MostrarEstudiantesAprobados(estudiantes);
                        break;
                    case 5:
                        MostrarEstudiantesReprobados(estudiantes);
                        break;
                    case 6:
                        Console.WriteLine("Saliendo del programa...");
                        programaCorriendo = false;
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Intente de nuevo.");
                        Thread.Sleep(1000);
                        break;
                }
            }
        }
        public static void AgregarEstudiante(List<Estudiante> estudiantes)
        {
            Console.Clear();
            Console.WriteLine("Ingrese el nombre del estudiante:");
            string nombre = Console.ReadLine();
            Console.WriteLine("Ingrese el CIF del estudiante:");
            int cif;
            while (!int.TryParse(Console.ReadLine(), out cif))
            {
                Console.WriteLine("CIF inválido. Ingrese un número entero:");
            }
            estudiantes.Add(new Estudiante(nombre, cif));
            Console.WriteLine("Estudiante agregado correctamente.");
            Thread.Sleep(1000);
        }
        public static void AgregarNotaAEstudiante(List<Estudiante> estudiantes)
        {
            Console.Clear();
            Console.WriteLine("Ingrese el CIF del estudiante al que desea agregar nota:");
            int cif;
            while (!int.TryParse(Console.ReadLine(), out cif))
            {
                Console.WriteLine("CIF inválido. Ingrese un número entero:");
            }

            var estudiante = estudiantes.FirstOrDefault(e => e.CIF == cif);
            if (estudiante == null)
            {
                Console.WriteLine("No se encontró un estudiante con ese CIF.");
                Thread.Sleep(1000);
                return;
            }

            Console.WriteLine($"Agregando nota para {estudiante.nombre}. Ingrese 'salir' para finalizar.");

            while (true)
            {
                Console.WriteLine("Ingrese nombre de la materia (o 'salir'):");
                string materia = Console.ReadLine();
                if (materia.ToLower() == "salir")
                    break;

                double nota;
                while (true)
                {
                    Console.WriteLine("Ingrese la nota (0 a 100):");
                    if (double.TryParse(Console.ReadLine(), out nota) && nota >= 0 && nota <= 100)
                    {
                        break;
                    }
                    Console.WriteLine("Nota inválida. Debe estar entre 0 y 100.");
                }

                estudiante.notasDelEstudiante.Add(new NotaMateria { materia = materia, nota = nota });
                Console.WriteLine("Nota agregada correctamente.");
            }
        }
        public static void MostrarEstudiantesRegistrados(List<Estudiante> estudiantes)
        {
            Console.Clear();
            Console.WriteLine("Lista de estudiantes:\n");
            foreach (var estudiante in estudiantes)
            {
                Console.WriteLine($"Nombre: {estudiante.nombre}, CIF: {estudiante.CIF}");
            }

            Console.WriteLine("\nDesea ver las notas de un estudiante? (s/n)");
            string respuesta = Console.ReadLine().ToLower();

            if (respuesta == "s")
            {
                Console.WriteLine("\nIntroduce el CIF del estudiante para ver sus notas:");
                int cifBuscado;
                if (!int.TryParse(Console.ReadLine(), out cifBuscado))
                {
                    Console.WriteLine("CIF inválido.");
                    Console.ReadKey();
                    return;
                }

                var estudianteEncontrado = estudiantes.FirstOrDefault(e => e.CIF == cifBuscado);
                if (estudianteEncontrado != null)
                {
                    if (estudianteEncontrado.notasDelEstudiante.Count == 0)
                    {
                        Console.WriteLine($"El estudiante {estudianteEncontrado.nombre} no tiene notas registradas.");
                        Console.WriteLine("Presione enter para regresar al menú");
                    }
                    else
                    {
                        estudianteEncontrado.promedio = estudianteEncontrado.CalcularPromedio();
                        Console.WriteLine($"\n-----Notas de {estudianteEncontrado.nombre}-----");
                        for (int i = 0; i < estudianteEncontrado.notasDelEstudiante.Count; i++)
                        {
                            var nota = estudianteEncontrado.notasDelEstudiante[i];
                            Console.WriteLine($"{i + 1}. Materia: {nota.materia}, Nota: {nota.nota}");
                        }
                        Console.WriteLine($"Promedio: {estudianteEncontrado.promedio:F2}, Aprobado: {estudianteEncontrado.EstaAprobado()}");
                        Console.WriteLine("Presione enter para regresar al menú");
                    }
                }
                else
                {
                    Console.WriteLine("No se encontró un estudiante con ese CIF.");
                    Console.WriteLine("Presione enter para regresar al menú");
                }
            }
            else if (respuesta == "n")
            {
                Console.WriteLine("Presione enter para regresar al menú");
            }
            else
            {
                Console.WriteLine("Respuesta no válida. Presione enter para regresar al menú");
            }

            Console.ReadKey();
        }


        public static void MostrarEstudiantesAprobados(List<Estudiante> estudiantes)
        {
            Console.Clear();
            Console.WriteLine("Lista de estudiantes aprobados:\n");
            var estudiantesAprobados = estudiantes.Where(e => e.EstaAprobado()).ToList();
            if (estudiantesAprobados.Count == 0)
            {
                Console.WriteLine("No hay estudiantes aprobados.");
                Console.WriteLine("Presione enter para regresar al menu");
            }
            else
            {
                foreach (var estudiante in estudiantesAprobados)
                {
                    estudiante.promedio = estudiante.CalcularPromedio();
                    Console.WriteLine($"Nombre: {estudiante.nombre}, CIF: {estudiante.CIF}, Promedio: {estudiante.promedio:F2}");
                    Console.WriteLine("Presione enter para regresar al menu");
                }
            }
            Console.ReadKey();
        }

        public static void MostrarEstudiantesReprobados(List<Estudiante> estudiantes)
        {
            Console.Clear();
            Console.WriteLine("Lista de estudiantes reprobados:\n");
            var estudiantesReprobados = estudiantes.Where(e => !e.EstaAprobado()).ToList();
            if (estudiantesReprobados.Count == 0)
            {
                Console.WriteLine("No hay estudiantes reprobados.");
                Console.WriteLine("Presione enter para regresar al menu");
            }
            else
            {
                foreach (var estudiante in estudiantesReprobados)
                {
                    estudiante.promedio = estudiante.CalcularPromedio();
                    Console.WriteLine($"Nombre: {estudiante.nombre}, CIF: {estudiante.CIF}, Promedio: {estudiante.promedio:F2}");
                    Console.WriteLine("Presione enter para regresar al menu");
                }
            }
            Console.ReadKey();
        }
    }

    // Data Class
    public class Estudiante
    {
        public string nombre;
        public int CIF;
        public List<NotaMateria> notasDelEstudiante;
        public double promedio;

        public Estudiante(string nombre, int CIF)
        {
            this.nombre = nombre;
            this.CIF = CIF;
            notasDelEstudiante = new List<NotaMateria>();
        }
        public double CalcularPromedio()
        {
            if (this.notasDelEstudiante == null || this.notasDelEstudiante.Count == 0)
            {
                return 0;
            }
            else
            {
                return this.notasDelEstudiante.Average(n => n.nota);
            }
        }
        public bool EstaAprobado()
        {
            promedio = CalcularPromedio();
            return promedio >= 80;
        }
    }

    public class NotaMateria
    {
        public string materia { get; set; }
        public double nota { get; set; }
    }
}
