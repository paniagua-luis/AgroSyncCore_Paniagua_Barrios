using System.Globalization;

namespace AgroSyncCore;

class Program
{
    static List<RegistroAcopio> registros = new();
    static bool hayInternet = false; // inicia en modo campo sin señal

    static async Task Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // Al iniciar: recuperar lo guardado en disco
        registros = PersistenciaLocal.CargarDeDisco();

        bool salir = false;
        while (!salir)
        {
            MostrarMenu();
            string? opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    RegistrarAcopio();
                    break;
                case "2":
                    hayInternet = !hayInternet;
                    Console.WriteLine($"Red cambiada a: {(hayInternet ? "[CON SEÑAL]" : "[SIN SEÑAL]")}");
                    break;
                case "3":
                    await SincronizadorNube.SincronizarAsync(registros, hayInternet);
                    break;
                case "4":
                    VerReporte();
                    break;
                case "5":
                    salir = true;
                    break;
                default:
                    Console.WriteLine("Opción no válida.");
                    break;
            }
        }
    }

    static void MostrarMenu()
    {
        Console.WriteLine();
        Console.WriteLine($"=== AgroSync Tarija Core  {(hayInternet ? "[CON SEÑAL]" : "[SIN SEÑAL]")} ===");
        Console.WriteLine("1. Registrar nuevo acopio en campo");
        Console.WriteLine("2. Cambiar estado de red (Campo/Ciudad)");
        Console.WriteLine("3. Sincronizar datos pendientes con la nube");
        Console.WriteLine("4. Ver reporte de acopio");
        Console.WriteLine("5. Salir");
        Console.Write("Elige una opción: ");
    }

    static void RegistrarAcopio()
    {
        Console.Write("Productor (ej. Finca El Valle – Uriondo): ");
        string productor = (Console.ReadLine() ?? "").Trim();
        if (string.IsNullOrWhiteSpace(productor))
        {
            Console.WriteLine("Error: el productor no puede estar vacío.");
            return;
        }

        Console.Write("Producto (ej. Uva Moscatel): ");
        string producto = (Console.ReadLine() ?? "").Trim();
        if (string.IsNullOrWhiteSpace(producto))
        {
            Console.WriteLine("Error: el producto no puede estar vacío.");
            return;
        }

        Console.Write("Kilos: ");
        string entrada = (Console.ReadLine() ?? "").Replace(',', '.');
        if (!double.TryParse(entrada, NumberStyles.Float, CultureInfo.InvariantCulture, out double kilos) || kilos <= 0)
        {
            Console.WriteLine("Error: los kilos deben ser un número mayor a 0.");
            return;
        }

        var nuevo = new RegistroAcopio
        {
            Id = registros.Count == 0 ? 1 : registros.Max(r => r.Id) + 1,
            Productor = productor,
            Producto = producto,
            Kilos = kilos,
            FechaRegistro = DateTime.Now,
            EstadoSync = "PENDIENTE"
        };

        registros.Add(nuevo);
        PersistenciaLocal.GuardarEnDisco(registros); // guardado inmediato
        Console.WriteLine($"Registro #{nuevo.Id} guardado en disco como PENDIENTE.");
    }

    static void VerReporte()
    {
        Console.WriteLine("\n--- REPORTE DE ACOPIO ---");
        if (registros.Count == 0)
        {
            Console.WriteLine("No hay registros.");
            return;
        }

        foreach (var r in registros)
        {
            Console.WriteLine($"#{r.Id} | {r.Productor} | {r.Producto} | {r.Kilos.ToString("F2", CultureInfo.InvariantCulture)} kg | {r.FechaRegistro:dd/MM/yyyy HH:mm} | {r.EstadoSync}");
        }

        int pend = registros.Count(r => r.EstadoSync == "PENDIENTE");
        int sinc = registros.Count(r => r.EstadoSync == "SINCRONIZADO");
        double total = registros.Sum(r => r.Kilos);

        Console.WriteLine("-------------------------");
        Console.WriteLine($"Total de registros: {registros.Count}");
        Console.WriteLine($"PENDIENTE: {pend}");
        Console.WriteLine($"SINCRONIZADO: {sinc}");
        Console.WriteLine($"Suma total de kilos: {total.ToString("F2", CultureInfo.InvariantCulture)} kg");
    }
}
