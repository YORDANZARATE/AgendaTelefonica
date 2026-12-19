
using System;

class Contacto
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public string Telefono { get; set; }
    public string Correo { get; set; }
    public char Categoria { get; set; }
    public bool Favorito { get; set; }

    public Contacto(int id, string nombre, string telefono,
                    string correo, char categoria, bool favorito)
    {
        Id = id;
        Nombre = nombre;
        Telefono = telefono;
        Correo = correo;
        Categoria = categoria;
        Favorito = favorito;
    }
}

struct Estadistica
{
    public int TotalContactos;
    public int TotalFavoritos;
    public double PorcentajeFavoritos;
}

class AgendaTelefonica
{
    private Contacto[] contactos = new Contacto[100];
    private string[,] matrizContactos = new string[100, 3];
    private int cantidad = 0;

    public void RegistrarContacto()
    {
        if (cantidad >= contactos.Length)
        {
            Console.WriteLine("La agenda esta llena.");
            return;
        }

        Console.Write("Nombre: ");
        string nombre = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(nombre))
        {
            Console.WriteLine("El nombre no puede estar vacio.");
            return;
        }

        Console.Write("Telefono: ");
        string telefono = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(telefono))
        {
            Console.WriteLine("El telefono es obligatorio.");
            return;
        }

        Console.Write("Correo electronico: ");
        string correo = Console.ReadLine() ?? "";

        Console.Write("Categoria (F = Familia, A = Amigo, T = Trabajo): ");
        string entrada = Console.ReadLine() ?? "";

        char categoria = entrada.Length > 0
            ? char.ToUpper(entrada[0]) : 'A';

        Console.Write("Es favorito? (S/N): ");
        string respuesta = Console.ReadLine() ?? "";
        bool favorito = respuesta.Trim().ToUpper() == "S";

        int id = cantidad + 1;

        Contacto nuevo = new Contacto(
            id, nombre, telefono, correo, categoria, favorito
        );

        contactos[cantidad] = nuevo;

        matrizContactos[cantidad, 0] = nombre;
        matrizContactos[cantidad, 1] = telefono;
        matrizContactos[cantidad, 2] = correo;

        cantidad++;

        Console.WriteLine("Contacto registrado correctamente.");
    }

    public void VisualizarContactos()
    {
        if (cantidad == 0)
        {
            Console.WriteLine("No existen contactos registrados.");
            return;
        }

        Console.WriteLine("\n===== LISTA DE CONTACTOS =====");

        for (int i = 0; i < cantidad; i++)
        {
            Console.WriteLine("--------------------------------");
            Console.WriteLine("ID: " + contactos[i].Id);
            Console.WriteLine("Nombre: " + matrizContactos[i, 0]);
            Console.WriteLine("Telefono: " + matrizContactos[i, 1]);
            Console.WriteLine("Correo: " + matrizContactos[i, 2]);
            Console.WriteLine("Categoria: " + contactos[i].Categoria);
            Console.WriteLine("Favorito: " +
                (contactos[i].Favorito ? "Si" : "No"));
        }
    }

    public void ConsultarContacto()
    {
        Console.Write("Ingrese el nombre que desea buscar: ");
        string busqueda = Console.ReadLine() ?? "";

        bool encontrado = false;

        for (int i = 0; i < cantidad; i++)
        {
            if (contactos[i].Nombre.Contains(
                busqueda, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("\nContacto encontrado:");
                Console.WriteLine("Nombre: " + contactos[i].Nombre);
                Console.WriteLine("Telefono: " + contactos[i].Telefono);
                Console.WriteLine("Correo: " + contactos[i].Correo);
                Console.WriteLine("Categoria: " + contactos[i].Categoria);
                Console.WriteLine("Favorito: " +
                    (contactos[i].Favorito ? "Si" : "No"));

                encontrado = true;
            }
        }

        if (!encontrado)
        {
            Console.WriteLine("No se encontro el contacto.");
        }
    }

    public void MostrarReporte()
    {
        Estadistica reporte = new Estadistica();

        reporte.TotalContactos = cantidad;
        reporte.TotalFavoritos = 0;

        for (int i = 0; i < cantidad; i++)
        {
            if (contactos[i].Favorito)
            {
                reporte.TotalFavoritos++;
            }
        }

        reporte.PorcentajeFavoritos = cantidad > 0
            ? (double)reporte.TotalFavoritos / cantidad * 100
            : 0;

        Console.WriteLine("\n===== REPORTE ESTADISTICO =====");
        Console.WriteLine("Total de contactos: " + reporte.TotalContactos);
        Console.WriteLine("Contactos favoritos: " + reporte.TotalFavoritos);
        Console.WriteLine("Porcentaje de favoritos: " +
            reporte.PorcentajeFavoritos.ToString("F2") + "%");
    }
}

class Program
{
    static void Main(string[] args)
    {
        AgendaTelefonica agenda = new AgendaTelefonica();
        int opcion;

        do
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("==================================");
            Console.WriteLine("       AGENDA TELEFONICA");
            Console.WriteLine("==================================");
            Console.ResetColor();

            Console.WriteLine("1. Registrar contacto");
            Console.WriteLine("2. Visualizar contactos");
            Console.WriteLine("3. Consultar contacto");
            Console.WriteLine("4. Reporte de resumen");
            Console.WriteLine("5. Salir");
            Console.WriteLine("----------------------------------");
            Console.Write("Seleccione una opcion: ");

            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                opcion = 0;
                Console.WriteLine("Debe ingresar un numero.");
            }
            else
            {
                switch (opcion)
                {
                    case 1:
                        agenda.RegistrarContacto();
                        break;

                    case 2:
                        agenda.VisualizarContactos();
                        break;

                    case 3:
                        agenda.ConsultarContacto();
                        break;

                    case 4:
                        agenda.MostrarReporte();
                        break;

                    case 5:
                        Console.WriteLine("Gracias por utilizar la agenda.");
                        break;

                    default:
                        Console.WriteLine("Opcion no valida.");
                        break;
                }
            }

            if (opcion != 5)
            {
                Console.WriteLine("\nPresione una tecla para continuar...");
                Console.ReadKey();
            }

        } while (opcion != 5);
    }
}
