

namespace LibreriaClases
{
    public class Estante
    {
        public int NumeroEstante { get; set; }
        public int CapacidadMaxima { get; set; }
        public List<Libro> LibrosEnEstante { get; set; }

        public void MostrarContenido()
        {
            Console.WriteLine($"Número de Estante: {NumeroEstante}");
            Console.WriteLine($"Capacidad Máxima: {CapacidadMaxima}\n");
            Console.WriteLine("Libros en el Estante:");
            if (LibrosEnEstante != null)
            {
                foreach (var libro in LibrosEnEstante)
                {
                    libro.MostrarInformacion();
                    Console.WriteLine();
                }
            }
            else
            {
                Console.WriteLine("No hay libros en este estante... ¡Por ahora, pero vienen más en camino!.");
            }

        }
    }
}
