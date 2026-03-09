using System;
using System.Collections.Generic;
using System.Linq;

namespace TorneoFutbolUEA
{
    class Program
    {
        // Estructura: Diccionario (Mapa) con Conjuntos (Sets)
        static Dictionary<string, HashSet<string>> torneo = new Dictionary<string, HashSet<string>>();

        static void Main(string[] args)
        {
            int opcion;
            do
            {
                Console.WriteLine("\n========================================");
                Console.WriteLine("   SISTEMA DE GESTIÓN DE TORNEO UEA   ");
                Console.WriteLine("========================================");
                Console.WriteLine("1. Registrar Equipo");
                Console.WriteLine("2. Registrar Jugador en Equipo");
                Console.WriteLine("3. Buscar Jugador (Búsqueda Global)");
                Console.WriteLine("4. Eliminar Jugador de un Equipo");
                Console.WriteLine("5. Ver Reporte General");
                Console.WriteLine("6. Salir");
                Console.Write("Seleccione una opción: ");
                
                if (int.TryParse(Console.ReadLine(), out opcion))
                {
                    switch (opcion)
                    {
                        case 1: RegistrarEquipo(); break;
                        case 2: RegistrarJugador(); break;
                        case 3: BuscarJugador(); break;
                        case 4: EliminarJugador(); break;
                        case 5: VisualizarReporte(); break;
                    }
                }
            } while (opcion != 6);
        }

        static void RegistrarEquipo()
        {
            Console.Write("Nombre del nuevo equipo: ");
            string equipo = Console.ReadLine().Trim().ToUpper();
            if (!string.IsNullOrEmpty(equipo) && torneo.TryAdd(equipo, new HashSet<string>()))
                Console.WriteLine("-> Equipo registrado exitosamente.");
            else 
                Console.WriteLine("-> Error: El equipo ya existe o el nombre es inválido.");
        }

        static void RegistrarJugador()
        {
            Console.Write("Equipo de destino: ");
            string equipo = Console.ReadLine().ToUpper();
            if (torneo.ContainsKey(equipo))
            {
                Console.Write("Nombre del jugador: ");
                string jugador = Console.ReadLine();
                if (torneo[equipo].Add(jugador)) 
                    Console.WriteLine($"-> {jugador} ha sido inscrito en {equipo}.");
                else 
                    Console.WriteLine("-> Error: El jugador ya está registrado en este equipo.");
            }
            else Console.WriteLine("-> Error: Equipo no encontrado.");
        }

        static void BuscarJugador()
        {
            Console.Write("Nombre del jugador a buscar: ");
            string nombre = Console.ReadLine();
            bool encontrado = false;

            foreach (var equipo in torneo)
            {
                if (equipo.Value.Contains(nombre))
                {
                    Console.WriteLine($"-> Resultado: {nombre} juega para el equipo '{equipo.Key}'.");
                    encontrado = true;
                    break; 
                }
            }
            if (!encontrado) Console.WriteLine("-> El jugador no se encuentra en ningún equipo.");
        }

        static void EliminarJugador()
        {
            Console.Write("Equipo del jugador: ");
            string equipo = Console.ReadLine().ToUpper();
            if (torneo.ContainsKey(equipo))
            {
                Console.Write("Nombre del jugador a eliminar: ");
                string jugador = Console.ReadLine();
                if (torneo[equipo].Remove(jugador))
                    Console.WriteLine("-> Jugador eliminado correctamente.");
                else
                    Console.WriteLine("-> El jugador no existe en ese equipo.");
            }
            else Console.WriteLine("-> Equipo no encontrado.");
        }

        static void VisualizarReporte()
        {
            Console.WriteLine("\n--- REPORTE DETALLADO DEL TORNEO ---");
            if (torneo.Count == 0) Console.WriteLine("No hay equipos registrados.");
            
            foreach (var equipo in torneo)
            {
                Console.WriteLine($"\n[EQUIPO: {equipo.Key}]");
                Console.WriteLine("Nómina: " + (equipo.Value.Count > 0 ? string.Join(", ", equipo.Value) : "Vacia"));
            }
        }
    }
}