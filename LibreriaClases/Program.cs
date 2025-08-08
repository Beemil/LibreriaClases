using LibreriaClases;

Libro libro1 = new Libro();
libro1.Titulo = "Veil";
libro1.Autor = "Kotteri";
libro1.AñoPublicacion = 2024;
libro1.MostrarInformacion();
Console.WriteLine();

Libro libro2 = new Libro();
libro2.Titulo = "Heartlees";
libro2.Autor = "Marissa Meyer";
libro2.AñoPublicacion = 2016;
libro2.MostrarInformacion();
Console.WriteLine();

Libro libro3 = new Libro();
libro3.Titulo = "La Cabaña del tío Tom";
libro3.Autor = "Harriet Beecher Stowe";
libro3.AñoPublicacion = 1852;
libro3.MostrarInformacion();
Console.WriteLine();

Persona persona1 = new Persona();
persona1.Nombre = "Alexis";
persona1.Apellido = "Ventura";
persona1.Edad = 27;
persona1.Saludar();
Console.WriteLine();

Persona persona2 = new Persona();
persona2.Nombre = "Josefina";
persona2.Apellido = "Reyes";
persona2.Edad = 53;
persona2.Saludar();
Console.WriteLine();

Estante estante = new Estante();
estante.NumeroEstante = 1;
estante.CapacidadMaxima = 6;
estante.LibrosEnEstante = new List<Libro> { libro1, libro2, libro3 };
estante.MostrarContenido();
Console.WriteLine();
