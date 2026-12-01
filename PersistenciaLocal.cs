using System.Text.Json;

namespace AgroSyncCore;

public static class PersistenciaLocal
{
    // El archivo queda en bin/Debug/net8.0/acopio_local.json
    public static readonly string RutaArchivo =
        Path.Combine(AppContext.BaseDirectory, "acopio_local.json");

    private static readonly JsonSerializerOptions Opciones = new() { WriteIndented = true };

    public static List<RegistroAcopio> CargarDeDisco()
    {
        if (!File.Exists(RutaArchivo))
            return new List<RegistroAcopio>();

        try
        {
            string json = File.ReadAllText(RutaArchivo);
            return JsonSerializer.Deserialize<List<RegistroAcopio>>(json)
                   ?? new List<RegistroAcopio>();
        }
        catch (JsonException)
        {
            Console.WriteLine("Aviso: el archivo local está dañado. Se inicia con lista vacía.");
            return new List<RegistroAcopio>();
        }
    }

    public static void GuardarEnDisco(List<RegistroAcopio> lista)
    {
        string json = JsonSerializer.Serialize(lista, Opciones);
        File.WriteAllText(RutaArchivo, json);
    }
}
