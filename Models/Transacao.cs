namespace ContaDigital.API.Models;

public class Transacao
{
    
    public int Id { get; set; }

    
    public string IdTransacao { get; set; } = string.Empty;

    public string Tipo { get; set; } = string.Empty;

    public decimal Valor { get; set; }

    public DateTime Data { get; set; } = DateTime.UtcNow;

    public int ContaDestinoId { get; set; }

    public int ContaId { get; set; }
}