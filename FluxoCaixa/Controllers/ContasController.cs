using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using FluxoCaixa.Data;
using FluxoCaixa.Models;
using Microsoft.AspNetCore.Authorization;

namespace FluxoCaixa.Controllers
{
    [Authorize]
    public class ContasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ContasController(ApplicationDbContext context)
        {
            _context = context;
        }



        // GET: Contas
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Contas.Include(c => c.TipoConta)
                .OrderBy(c => c.Pago) // true (pagas) vem antes de false (não pagas)
                .ThenBy(c => c.DataValidade)  // dentro de cada grupo, ordena por data
                .ToListAsync();
            return View(await applicationDbContext);
        }

        // GET: Busca
        public async Task<IActionResult> Buscar(string? termo)
        {
            // Guardar o termo da busca em uma variável ViewData
            ViewData["termoBusca"] = termo;

            // Listar todas as contas cadastradas no banco de dados
            List<Conta> listaContas = await _context.Contas
                .Include(c => c.TipoConta)
                .OrderBy(c => c.Pago)
                .ThenBy(c => c.DataValidade)
                .ToListAsync();

            // Filtrar somente as contas que contem o termo procurado no nome, tipo e valor da conta
            if (!string.IsNullOrEmpty(termo))
            {
                termo = termo.Trim();
                termo = termo.ToLower();

                listaContas = await _context.Contas.Where(p =>
                    p.Nome.ToLower().Contains(termo) ||                // busca por nome
                p.TipoConta.Tipo.ToLower().Contains(termo) ||      // busca por tipo
                p.Valor.ToString().Contains(termo)                 // busca por valor
            )
            .OrderBy(c => c.Pago)              // 👈 reaplica a mesma ordenação
            .ThenBy(c => c.DataValidade)     // 👈 garante que a busca obedeça à ordem
            .ToListAsync();

            }
            return View("Index", listaContas);
        }

        // GET: Contas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var conta = await _context.Contas
                .Include(c => c.TipoConta)
                .FirstOrDefaultAsync(m => m.ContaId == id);
            if (conta == null)
            {
                return NotFound();
            }

            return View(conta);
        }

        // GET: Contas/Create
        public IActionResult Create()
        {
            ViewData["TipoContaId"] = new SelectList(_context.TiposContas, "TipoContaId", "Tipo");
            return View();

        }

        // POST: Contas/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ContaId,Nome,TipoContaId,Valor,DataValidade,Pago")] Conta conta)
        {
            if (ModelState.IsValid)
            {
                _context.Add(conta);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["TipoContaId"] = new SelectList(_context.TiposContas, "TipoContaId", "Tipo", conta.TipoContaId);
            return View(conta);
        }

        // GET: Contas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var conta = await _context.Contas.FindAsync(id);
            if (conta == null)
            {
                return NotFound();
            }
            ViewData["TipoContaId"] = new SelectList(_context.TiposContas, "TipoContaId", "Tipo", conta.TipoContaId);
            return View(conta);
        }

        // POST: Contas/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ContaId,Nome,TipoContaId,Valor,DataValidade,Pago")] Conta conta)
        {
            if (id != conta.ContaId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(conta);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ContaExists(conta.ContaId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["TipoContaId"] = new SelectList(_context.TiposContas, "TipoContaId", "Tipo", conta.TipoContaId);
            return View(conta);
        }

        // GET: Contas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var conta = await _context.Contas
                .Include(c => c.TipoConta)
                .FirstOrDefaultAsync(m => m.ContaId == id);
            if (conta == null)
            {
                return NotFound();
            }

            return View(conta);
        }

        // POST: Contas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var conta = await _context.Contas.FindAsync(id);
            if (conta != null)
            {
                _context.Contas.Remove(conta);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ContaExists(int id)
        {
            return _context.Contas.Any(e => e.ContaId == id);
        }
    }
}
