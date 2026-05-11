using ContaDigital.API.DTOs;
using ContaDigital.API.Models;
using ContaDigital.API.Repositories;

namespace ContaDigital.API.Services;

public class ContaService
{
    private readonly ContaRepository _repo;

    public ContaService(ContaRepository repo)
    {
        _repo = repo;
    }

    public async Task<Conta> CriarContaAsync(CriarContaDto dto)
    {
        if (dto.Cpf.Length != 11)
            throw new Exception("CPF deve conter 11 dígitos");

        var conta = new Conta
        {
            Nome = dto.Nome,
            Cpf = dto.Cpf,
            Email = dto.Email,
            Telefone = dto.Telefone,
            Saldo = 0
        };

        return await _repo.CriarAsync(conta);
    }

    public async Task DepositarAsync(int contaId, decimal valor)
    {
        var conta = await _repo.ObterPorIdAsync(contaId)
            ?? throw new Exception("Conta não encontrada");

        if (valor <= 0)
            throw new Exception("Valor inválido");

        conta.Saldo += valor;

        conta.Transacoes.Add(new Transacao
        {
            IdTransacao = GerarIdTransacao(conta.Id),
            Tipo = "Deposito",
            Valor = valor,
            ContaDestinoId = contaId,
            ContaId = contaId
        });

        await _repo.SalvarAsync();
    }

    public async Task TransferirAsync(TransferenciaDto dto)
    {
        var origem = await _repo.ObterPorIdAsync(dto.ContaOrigemId)
            ?? throw new Exception("Conta origem não encontrada");

        var destino = await _repo.ObterPorIdAsync(dto.ContaDestinoId)
            ?? throw new Exception("Conta destino não encontrada");

        if (dto.Valor <= 0)
            throw new Exception("Valor inválido");

        if (origem.Saldo < dto.Valor)
            throw new Exception("Saldo insuficiente");

        origem.Saldo -= dto.Valor;
        destino.Saldo += dto.Valor;

        origem.Transacoes.Add(new Transacao
        {
            IdTransacao = GerarIdTransacao(origem.Id),
            Tipo = "Transferencia Enviada",
            Valor = dto.Valor,
            ContaDestinoId = destino.Id,
            ContaId = origem.Id
        });

        destino.Transacoes.Add(new Transacao
        {
            IdTransacao = GerarIdTransacao(destino.Id),
            Tipo = "Transferencia Recebida",
            Valor = dto.Valor,
            ContaDestinoId = origem.Id,
            ContaId = destino.Id
        });

        await _repo.SalvarAsync();
    }

    public async Task<decimal> ObterSaldoAsync(int id)
    {
        var conta = await _repo.ObterPorIdAsync(id)
            ?? throw new Exception("Conta não encontrada");

        return conta.Saldo;
    }

    public async Task<List<Transacao>> ExtratoAsync(int id)
    {
        var conta = await _repo.ObterPorIdAsync(id)
            ?? throw new Exception("Conta não encontrada");

        return conta.Transacoes;
    }

    private string GerarIdTransacao(int contaId)
    {
        var dia = DateTime.Now.Day.ToString("D2");

        var random = new Random();

        var sequencia = random.Next(1, 100).ToString("D2");

        return $"{dia}{contaId:D2}{sequencia}";
    }
}