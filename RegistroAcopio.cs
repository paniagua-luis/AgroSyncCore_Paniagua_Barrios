namespace AgroSyncCore;

public class RegistroAcopio
{
    public int Id { get; set; }
    public string Productor { get; set; } = "";
    public string Producto { get; set; } = "";
    public double Kilos { get; set; }
    public DateTime FechaRegistro { get; set; }
    public string EstadoSync { get; set; } = "PENDIENTE";
}
