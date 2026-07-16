using System;
using ParqueDiversiones.Servicios;

namespace ParqueDiversiones
{
    class Program
    {
        static void Main(string[] args)
        {
            // Instancia del servicio (Capa de negocio)
            ServicioAtraccion servicio = new ServicioAtraccion();
            
            bool continuar = true;

            Console.WriteLine(" BIENVENIDO AL SISTEMA DE ATRACCIÓN - PARQUE DE DIVERSIONES 🎢");
            Console.WriteLine("Estructura de datos utilizada: COLA (FIFO) | Capacidad: 30 asientos\n");

            while (continuar)
            {
                Console.WriteLine("\n--- MENÚ PRINCIPAL ---");
                Console.WriteLine("1. Registrar persona en cola (Llegada)");
                Console.WriteLine("2. Atender persona (Sube a la atracción)");
                Console.WriteLine("3. Ver siguiente en cola");
                Console.WriteLine("4. Buscar persona por Ticket");
                Console.WriteLine("5. Ver cantidad de personas en espera");
                Console.WriteLine("6. REPORTERÍA: Listar toda la cola");
                Console.WriteLine("7. Salir del sistema");
                Console.Write("Seleccione una opción: ");

                string opcion = Console.ReadLine() ?? "";

                switch (opcion)
                {
                    case "1":
                        Console.Write("Ingrese el nombre de la persona: ");
                        string nombre = Console.ReadLine () ?? "";
                        Console.Write("Ingrese el número de ticket: ");
                        if (int.TryParse(Console.ReadLine() ?? "", out int ticket))
                        {
                            servicio.RegistrarPersona(nombre, ticket);
                        }
                        else { Console.WriteLine("❌ Número de ticket inválido."); }
                        break;

                    case "2":
                        servicio.AtenderPersona();
                        break;

                    case "3":
                        servicio.VerSiguienteEnCola();
                        break;

                    case "4":
                        Console.Write("Ingrese el número de ticket a buscar: ");
                        if (int.TryParse(Console.ReadLine() ?? "", out int ticketBuscar))
                        {
                            servicio.BuscarPersona(ticketBuscar);
                        }
                        else { Console.WriteLine("❌ Número de ticket inválido."); }
                        break;

                    case "5":
                        Console.WriteLine($"\n Hay {servicio.ObtenerCantidadEnEspera()} personas en espera.");
                        break;

                    case "6":
                        servicio.MostrarReporteríaCompleta();
                        break;

                    case "7":
                        continuar = false;
                        Console.WriteLine("\n👋 Gracias por usar el sistema. ¡Hasta pronto!");
                        break;

                    default:
                        Console.WriteLine("\n️ Opción no válida. Intente de nuevo.");
                        break;
                }
            }
        }
    }
}