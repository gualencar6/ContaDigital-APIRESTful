namespace ContaDigital.API.Models;

public class Conta
{
    public int Id { get; set; }

    public string Nome { get; set; } = string.Empty;
    public string Cpf { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;

    public decimal Saldo { get; set; } = 0;

    public List<Transacao> Transacoes { get; set; } = new();
}