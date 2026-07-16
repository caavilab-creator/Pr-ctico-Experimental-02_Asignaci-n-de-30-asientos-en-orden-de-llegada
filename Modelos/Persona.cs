namespace ParqueDiversiones.Modelos
{
    public class Persona
    {
        // Atributos tipados
        public string Nombre { get; set; }
        public int NumeroTicket { get; set; }

        // Constructor
        public Persona(string nombre, int numeroTicket)
        {
            Nombre = nombre;
            NumeroTicket = numeroTicket;
        }

        // Método para mostrar datos de forma legible
        public override string ToString()
        {
            return $"[Ticket #{NumeroTicket}] - {Nombre}";
        }
    }
}