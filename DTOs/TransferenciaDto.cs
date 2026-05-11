namespace ContaDigital.API.DTOs;

public class TransferenciaDto
{
    public int ContaOrigemId { get; set; }
    public int ContaDestinoId { get; set; }
    public decimal Valor { get; set; }
}