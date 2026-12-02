namespace AgendaContactos;

// Controla el menu de la agenda
public static class AgendaConsola
{
    public static void Ejecutar()
    {
        var agenda = new ListaEnlazadaAgenda();
        var salir = false;

        while (!salir)
        {
            LimpiarPantalla();
            MostrarMenu();

            switch (Console.ReadLine())
            {
                case "1": AgregarContacto(agenda); break;
                case "2": EliminarContacto(agenda); break;
                case "3": MostrarContactos(agenda); break;
                case "4": salir = true; break;
                default:
                    Console.WriteLine("Opcion no valida.");
                    Pausar();
                    break;
            }
        }
    }

    private static void MostrarMenu()
    {
        Console.WriteLine("=== AGENDA DE CONTACTOS ===");
        Console.WriteLine("1. Agregar contacto");
        Console.WriteLine("2. Eliminar contacto por nombre");
        Console.WriteLine("3. Mostrar todos los contactos");
        Console.WriteLine("4. Salir");
        Console.Write("Seleccione una opcion: ");
    }

    private static void AgregarContacto(ListaEnlazadaAgenda agenda)
    {
        Console.Write("Nombre: ");
        var nombre = Console.ReadLine()?.Trim();
        Console.Write("Telefono: ");
        var telefono = Console.ReadLine()?.Trim();
        Console.Write("Correo electronico: ");
        var correo = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(telefono) || string.IsNullOrWhiteSpace(correo))
            Console.WriteLine("Todos los campos son obligatorios.");
        else
        {
            agenda.Agregar(new Contacto(nombre, telefono, correo));
            Console.WriteLine("Contacto agregado correctamente.");
        }

        Pausar();
    }

    private static void EliminarContacto(ListaEnlazadaAgenda agenda)
    {
        Console.Write("Nombre del contacto que desea eliminar: ");
        var nombre = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(nombre))
            Console.WriteLine("Debe indicar un nombre.");
        else if (agenda.EliminarPorNombre(nombre))
            Console.WriteLine("Contacto eliminado correctamente.");
        else
            Console.WriteLine("No se encontro un contacto con ese nombre.");

        Pausar();
    }

    private static void MostrarContactos(ListaEnlazadaAgenda agenda)
    {
        Console.WriteLine();
        if (agenda.EstaVacia)
            Console.WriteLine("La agenda no tiene contactos.");
        else
        {
            Console.WriteLine("--- Contactos registrados ---");
            foreach (var contacto in agenda.ObtenerTodos())
            {
                Console.WriteLine(contacto);
                Console.WriteLine(new string('-', 30));
            }
        }

        Pausar();
    }

    private static void LimpiarPantalla()
    {
        if (!Console.IsOutputRedirected)
            Console.Clear();
    }

    private static void Pausar()
    {
        if (Console.IsInputRedirected)
            return;

        Console.WriteLine();
        Console.Write("Presione una tecla para continuar...");
        Console.ReadKey(intercept: true);
    }
}
