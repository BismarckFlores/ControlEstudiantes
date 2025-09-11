using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ControlEstudiantes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Estudiante> estudiantes = new List<Estudiante>();
            bool programaCorriendo = true;

            // ZONA DE PRUEBAS {
            estudiantes.Add(new Estudiante("Juan Perez", 123456));
            estudiantes[0].notasDelEstudiante.Add(new NotaMateria { materia = "Algebra01", nota = 80 });
            estudiantes[0].notasDelEstudiante.Add(new NotaMateria { materia = "Algebra02", nota = 85 });
            estudiantes[0].notasDelEstudiante.Add(new NotaMateria { materia = "Algebra03", nota = 90 });
            estudiantes.Add(new Estudiante("Maria Gomez", 654321));
            estudiantes[1].notasDelEstudiante.Add(new NotaMateria { materia = "Biologia01", nota = 80.0 });
            estudiantes[1].notasDelEstudiante.Add(new NotaMateria { materia = "Biologia02", nota = 92.0 });
            estudiantes[1].notasDelEstudiante.Add(new NotaMateria { materia = "Biologia03", nota = 70.0 });
            estudiantes.Add(new Estudiante("Carlos Sanchez", 112233));
            estudiantes[2].notasDelEstudiante.Add(new NotaMateria { materia = "Historia Mundial", nota = 76.0 });
            // }

            while (programaCorriendo)
            {
                Console.Clear();
                Console.WriteLine("-----Control de Estudiantes-----");
                Console.WriteLine("Seleccione una accion:");
                Console.WriteLine("1. Agregar estudiante");
                Console.WriteLine("2. Mostrar estudiantes");
                Console.WriteLine("3. Agregar nota a estudiante");
                Console.WriteLine("4. Mostrar estudiantes aprobados");
                Console.WriteLine("5. Mostrar estuduantes reprobados");
                Console.WriteLine("6. Salir");

                int opcion = int.Parse(Console.ReadLine());
                switch (opcion)
                {
                    case 1:
                        Console.WriteLine("> Esta caracteristica aun no esta implementada.");
                        Thread.Sleep(1000);
                        break;
                    case 2:
                        MostrarEstudiantesRegistrados(estudiantes);
                        break;
                    case 3:
                        Console.WriteLine("> Esta caracteristica aun no esta implementada.");
                        Thread.Sleep(1000);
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
                        Console.WriteLine("Opcion no valida. Intente de nuevo.");
                        Thread.Sleep(1000);
                        break;

                }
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
                int cifBuscado = int.Parse(Console.ReadLine());
                var estudianteEncontrado = estudiantes.FirstOrDefault(e => e.CIF == cifBuscado);
                if (estudianteEncontrado != null)
                {
                    Console.WriteLine($"\n-----Notas de {estudianteEncontrado.nombre}-----");
                    for (int i = 0; i < estudianteEncontrado.notasDelEstudiante.Count; i++)
                    {
                        var nota = estudianteEncontrado.notasDelEstudiante[i];
                        Console.WriteLine($"{i + 1}. Materia: {nota.materia}, Nota: {nota.nota}");
                    }
                    Console.WriteLine($"Promedio: {estudianteEncontrado.promedio:F2}, Aprobado: {estudianteEncontrado.EstaAprobado()}");
                }
                else
                {
                     Console.WriteLine("No se encontro un estudiante con ese CIF.");
                }
            }
            Console.ReadKey();
            return;
        }
        public static void MostrarEstudiantesAprobados(List<Estudiante> estudiantes)
        {
            Console.Clear();
            Console.WriteLine("Lista de estudiantes aprobados:\n");
            var estudiantesAprobados = estudiantes.Where(e => e.EstaAprobado()).ToList();
            if (estudiantesAprobados.Count == 0)
            {
                Console.WriteLine("No hay estudiantes aprobados.");
            }
            else
            {
                foreach (var estudiante in estudiantesAprobados)
                {
                    estudiante.promedio = estudiante.CalcularPromedio();
                    Console.WriteLine($"Nombre: {estudiante.nombre}, CIF: {estudiante.CIF}, Promedio: {estudiante.promedio:F2}");
                }
            }
            Console.ReadKey();
            return;
        }
        public static void MostrarEstudiantesReprobados(List<Estudiante> estudiantes)
        {
            Console.Clear();
            Console.WriteLine("Lista de estudiantes reprobados:\n");
            var estudiantesReprobados = estudiantes.Where(e => !e.EstaAprobado()).ToList();
            if (estudiantesReprobados.Count == 0)
            {
                Console.WriteLine("No hay estudiantes reprobados.");
            }
            else
            {
                foreach (var estudiante in estudiantesReprobados)
                {
                    estudiante.promedio = estudiante.CalcularPromedio();
                    Console.WriteLine($"Nombre: {estudiante.nombre}, CIF: {estudiante.CIF}, Promedio: {estudiante.promedio:F2}");
                }
            }
            Console.ReadKey();
            return;
        }
    }

    // Data classes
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
            if (promedio >= 80)
            {
                return true;
            }
            return false;
        }
    }
    public class NotaMateria
    {
        public string materia { get; set; }
        public double nota { get; set; }
    }
}
