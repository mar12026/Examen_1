using System;

class BibliotecaSolidarista
{
    //  CATÁLOGO BASE (vector)
    static string[] catalogo = new string[7]
    {
        "Nacidos de la Bruma",
        "El problema de los 3 cuerpos",
        "Tokyo Blues",
        "El nombre del viento",
        "Berserk",
        "One piece",
        "Caballo de troya"
    };

    //  NOMBRES DE CLIENTES
    // Máximo 20 préstamos registrados
    static string[] clientesPrestamo = new string[20];
    static double[,] prestamos = new double[20, 3];
    static int totalPrestamos = 0;   // contador de filas usadas

   
    //  PUNTO DE ENTRADA
    static void Main(string[] args)
    {
        Console.Title = "Biblioteca Solidarista";
        InicializarPrestamos();

        bool salir = false;
        while (!salir)
        {
            MostrarMenu();
            string opcion = Console.ReadLine()?.Trim() ?? "";

            switch (opcion)
            {
                case "1": MostrarCatalogo(); break;
                case "2": RegistrarPrestamo(); break;
                case "3": FinalizarPrestamo(); break;
                case "4": CancelarPrestamo(); break;
                case "5": MostrarPrestamos(); break;
                case "6": BuscarPorLibro(); break;
                case "0": salir = true; break;
                default:
                    MensajeError("Opción no válida. Intente de nuevo.");
                    break;
            }
        }

        Console.WriteLine("\n  Gracias por usar el sistema. ¡Hasta pronto!\n");
    }

    //  FUNCIÓN: Inicializar la matriz de préstamos con -1

    static void InicializarPrestamos()
    {
        for (int i = 0; i < 20; i++)
        {
            prestamos[i, 0] = -1;   // sin libro asignado
            prestamos[i, 1] = 0;
            prestamos[i, 2] = -1;   // sin estado
            clientesPrestamo[i] = "";
        }
    }

    //  Menú principal

    static void MostrarMenu()
    {
        Console.Clear();
        Console.WriteLine("╔══════════════════════════════════════════╗");
        Console.WriteLine("║     BIBLIOTECA SOLIDARISTA               ║");
        Console.WriteLine("╠══════════════════════════════════════════╣");
        Console.WriteLine("║  1. Ver catálogo de libros               ║");
        Console.WriteLine("║  2. Registrar préstamo                   ║");
        Console.WriteLine("║  3. Finalizar préstamo                   ║");
        Console.WriteLine("║  4. Cancelar préstamo                    ║");
        Console.WriteLine("║  5. Ver todos los préstamos              ║");
        Console.WriteLine("║  6. Buscar préstamos por libro           ║");
        Console.WriteLine("║  0. Salir                                ║");
        Console.WriteLine("╚══════════════════════════════════════════╝");
        Console.Write("  Seleccione una opción: ");
    }

   
    //  Catalogo completo
    
    static void MostrarCatalogo()
    {
        Console.Clear();
        Console.WriteLine("\n  ── CATÁLOGO DE LIBROS ──────────────────\n");

        for (int i = 0; i < catalogo.Length; i++)
        {
            Console.WriteLine($"  [{i}]  {catalogo[i]}");
        }

        Pausa();
    }

   
    //  Registro de prestamo
    
    static void RegistrarPrestamo()
    {
        Console.Clear();
        Console.WriteLine("\n  ── REGISTRAR PRÉSTAMO ──────────────────\n");

        if (totalPrestamos >= 20)
        {
            MensajeError("Capacidad máxima de préstamos alcanzada (20).");
            Pausa();
            return;
        }

        // Catálogo para referencia
        for (int i = 0; i < catalogo.Length; i++)
            Console.WriteLine($"  [{i}]  {catalogo[i]}");

        Console.WriteLine();

        // Lee nombre del cliente
        Console.Write("  Nombre del cliente : ");
        string nombre = Console.ReadLine()?.Trim() ?? "";
        if (nombre == "")
        {
            MensajeError("El nombre no puede estar vacío.");
            Pausa();
            return;
        }

        //  índice del libro
        Console.Write("  Índice del libro   : ");
        if (!int.TryParse(Console.ReadLine(), out int indiceLibro) ||
            indiceLibro < 0 || indiceLibro >= catalogo.Length)
        {
            MensajeError("Índice de libro no válido.");
            Pausa();
            return;
        }

        // Leer cantidad
        Console.Write("  Cantidad           : ");
        if (!int.TryParse(Console.ReadLine(), out int cantidad) || cantidad <= 0)
        {
            MensajeError("La cantidad debe ser un número entero positivo.");
            Pausa();
            return;
        }

       
        prestamos[totalPrestamos, 0] = indiceLibro;
        prestamos[totalPrestamos, 1] = cantidad;
        prestamos[totalPrestamos, 2] = 1;           // Estado: Activo
        clientesPrestamo[totalPrestamos] = nombre;

        totalPrestamos++;

        Console.WriteLine($"\n  ✔ Préstamo #{totalPrestamos - 1} registrado correctamente.");
        Console.WriteLine($"    Cliente : {nombre}");
        Console.WriteLine($"    Libro   : {catalogo[indiceLibro]}");
        Console.WriteLine($"    Cant.   : {cantidad}  |  Estado: ACTIVO");

        Pausa();
    }

    
    //  Termina un préstamo activo (estado = 2)
   
    static void FinalizarPrestamo()
    {
        Console.Clear();
        Console.WriteLine("\n  ── FINALIZAR PRÉSTAMO ──────────────────\n");

        MostrarPrestamosActivos();

        Console.Write("\n  Número de préstamo a finalizar: ");
        if (!int.TryParse(Console.ReadLine(), out int num) ||
            !PrestamoValido(num) || (int)prestamos[num, 2] != 1)
        {
            MensajeError("Número inválido o el préstamo no está activo.");
            Pausa();
            return;
        }

        prestamos[num, 2] = 2;   // Terminado
        Console.WriteLine($"\n  ✔ Préstamo #{num} marcado como FINALIZADO.");
        Pausa();
    }

   
    //  Cancela un préstamo activo (estado → 0)
   
    static void CancelarPrestamo()
    {
        Console.Clear();
        Console.WriteLine("\n  ── CANCELAR PRÉSTAMO ───────────────────\n");

        MostrarPrestamosActivos();

        Console.Write("\n  Número de préstamo a cancelar: ");
        if (!int.TryParse(Console.ReadLine(), out int num) ||
            !PrestamoValido(num) || (int)prestamos[num, 2] != 1)
        {
            MensajeError("Número inválido o el préstamo no está activo.");
            Pausa();
            return;
        }

        prestamos[num, 2] = 0;   // Cancelado
        Console.WriteLine($"\n  ✔ Préstamo #{num} marcado como CANCELADO.");
        Pausa();
    }

    
    //  Prestamos registrado
   
    static void MostrarPrestamos()
    {
        Console.Clear();
        Console.WriteLine("\n  ── REGISTRO COMPLETO DE PRÉSTAMOS ─────\n");

        if (totalPrestamos == 0)
        {
            Console.WriteLine("  No hay préstamos registrados.");
            Pausa();
            return;
        }

        Console.WriteLine($"  {"#",-4} {"Cliente",-22} {"Libro",-30} {"Cant",-6} {"Estado",-12}");
        Console.WriteLine($"  {new string('─', 76)}");

        for (int i = 0; i < totalPrestamos; i++)
        {
            int idxLibro = (int)prestamos[i, 0];
            int cant = (int)prestamos[i, 1];
            int estado = (int)prestamos[i, 2];

            string nombreLibro = (idxLibro >= 0 && idxLibro < catalogo.Length)
                                  ? catalogo[idxLibro] : "Desconocido";

            Console.WriteLine($"  {i,-4} {clientesPrestamo[i],-22} {nombreLibro,-30} {cant,-6} {DescripcionEstado(estado),-12}");
        }

        Pausa();
    }

   
    //  Buscador
    
    static void BuscarPorLibro()
    {
        Console.Clear();
        Console.WriteLine("\n  ── BUSCAR PRÉSTAMOS POR LIBRO ──────────\n");

        for (int i = 0; i < catalogo.Length; i++)
            Console.WriteLine($"  [{i}]  {catalogo[i]}");

        Console.Write("\n  Índice del libro a buscar: ");
        if (!int.TryParse(Console.ReadLine(), out int idx) ||
            idx < 0 || idx >= catalogo.Length)
        {
            MensajeError("Índice no válido.");
            Pausa();
            return;
        }

        Console.WriteLine($"\n  Resultados para: \"{catalogo[idx]}\"\n");
        bool encontrado = false;

        for (int i = 0; i < totalPrestamos; i++)
        {
            if ((int)prestamos[i, 0] == idx)
            {
                Console.WriteLine($"  Préstamo #{i}  |  Cliente: {clientesPrestamo[i],-20}" +
                                  $"  Cant: {(int)prestamos[i, 1]}  |  {DescripcionEstado((int)prestamos[i, 2])}");
                encontrado = true;
            }
        }

        if (!encontrado)
            Console.WriteLine("  No se encontraron préstamos para este libro.");

        Pausa();
    }

    
    //  Prestamos Activos
    
    static void MostrarPrestamosActivos()
    {
        bool hayActivos = false;
        for (int i = 0; i < totalPrestamos; i++)
        {
            if ((int)prestamos[i, 2] == 1)
            {
                int idxLibro = (int)prestamos[i, 0];
                Console.WriteLine($"  #{i,-4} {clientesPrestamo[i],-22} {catalogo[idxLibro],-30} Cant: {(int)prestamos[i, 1]}");
                hayActivos = true;
            }
        }
        if (!hayActivos)
            Console.WriteLine("  No hay préstamos activos en este momento.");
    }

    
    //  Validacion de prestamo
 
    static bool PrestamoValido(int numero)
    {
        return numero >= 0 && numero < totalPrestamos;
    }

    
    //  Convertidor de codigo a texto
   
    static string DescripcionEstado(int estado)
    {
        switch (estado)
        {
            case 0: return "CANCELADO";
            case 1: return "ACTIVO";
            case 2: return "FINALIZADO";
            default: return "DESCONOCIDO";
        }
    }

   
    //  Pausa
    
    static void Pausa()
    {
        Console.Write("\n  Presione Enter para continuar...");
        Console.ReadLine();
    }

    
    //  Codigo de error
   
    static void MensajeError(string mensaje)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"\n  ✖ {mensaje}");
        Console.ResetColor();
    }
}