using System.Net.Http.Json;

namespace AgroSyncCore;

public static class SincronizadorNube
{
    private const string UrlApi = "https://jsonplaceholder.typicode.com/posts";

    // Timeout de 5 segundos
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(5) };

    public static async Task SincronizarAsync(List<RegistroAcopio> registros, bool hayInternet)
    {
        var pendientes = registros.Where(r => r.EstadoSync == "PENDIENTE").ToList();

        if (!hayInternet)
        {
            Console.WriteLine($"Sin señal en campo. Tus {pendientes.Count} registros pendientes siguen seguros en disco.");
            return;
        }

        if (pendientes.Count == 0)
        {
            Console.WriteLine("No hay registros pendientes por sincronizar.");
            return;
        }

        Console.WriteLine($"Sincronizando {pendientes.Count} registro(s)...");

        foreach (var reg in pendientes)
        {
            try
            {
                HttpResponseMessage resp = await Http.PostAsJsonAsync(UrlApi, reg);

                if (resp.IsSuccessStatusCode) // 201 Created
                {
                    reg.EstadoSync = "SINCRONIZADO";
                    PersistenciaLocal.GuardarEnDisco(registros);
                    Console.WriteLine($"Registro #{reg.Id} -> HTTP {(int)resp.StatusCode} {resp.StatusCode} -> SINCRONIZADO");
                }
                else
                {
                    Console.WriteLine($"Registro #{reg.Id} rechazado: HTTP {(int)resp.StatusCode}. Sigue PENDIENTE.");
                }
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Error de red en registro #{reg.Id}: {ex.Message}. Sigue PENDIENTE.");
                break;
            }
            catch (TaskCanceledException)
            {
                Console.WriteLine($"Tiempo de espera agotado (5 s) en registro #{reg.Id}. Sigue PENDIENTE.");
                break;
            }
        }
    }
}
