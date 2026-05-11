
using ContaDigital.API.DTOs;
using ContaDigital.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace ContaDigital.API.Controllers;

[ApiController]
[Route("api/conta")]
public class ContaController : ControllerBase
{
    private readonly ContaService _service;

    public ContaController(ContaService service)
    {
        _service = service;
    }

    [HttpPost("criar")]
    public async Task<IActionResult> Criar([FromBody] CriarContaDto dto)
    {
        var conta = await _service.CriarContaAsync(dto);
        return Ok(conta);
    }

    [HttpPost("deposito")]
    public async Task<IActionResult> Deposito([FromBody] DepositoDto dto)
    {
        await _service.DepositarAsync(dto.ContaId, dto.Valor);
        return Ok("Depósito realizado com sucesso");
    }

    [HttpPost("transferencia")]
    public async Task<IActionResult> Transferencia([FromBody] TransferenciaDto dto)
    {
        await _service.TransferirAsync(dto);
        return Ok("Transferência realizada com sucesso");
    }

    [HttpGet("saldo/{id}")]
    public async Task<IActionResult> Saldo(int id)
    {
        var saldo = await _service.ObterSaldoAsync(id);
        return Ok(saldo);
    }

    [HttpGet("extrato/{id}")]
    public async Task<IActionResult> Extrato(int id)
    {
        var extrato = await _service.ExtratoAsync(id);
        return Ok(extrato);
    }
}