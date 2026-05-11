using ContaDigital.API.Data;
using ContaDigital.API.Models;
using Microsoft.EntityFrameworkCore;

namespace ContaDigital.API.Repositories;

public class ContaRepository
{
    private readonly AppDbContext _context;

    public ContaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Conta> CriarAsync(Conta conta)
    {
        _context.Contas.Add(conta);
        await _context.SaveChangesAsync();
        return conta;
    }

    public async Task<Conta?> ObterPorIdAsync(int id)
    {
        return await _context.Contas
            .Include(c => c.Transacoes)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<List<Conta>> ObterTodosAsync()
    {
        return await _context.Contas.ToListAsync();
    }

    public async Task SalvarAsync()
    {
        await _context.SaveChangesAsync();
    }
}