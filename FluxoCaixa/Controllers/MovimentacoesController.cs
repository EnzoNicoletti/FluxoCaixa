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
using Microsoft.AspNetCore.Identity;

namespace FluxoCaixa.Controllers
{
    [Authorize]
    public class MovimentacoesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly SignInManager<IdentityUser> _signInManager;

        public MovimentacoesController(ApplicationDbContext context, SignInManager<IdentityUser> signInManager)
        {
            _context = context;
            _signInManager = signInManager;
        }

        // GET: Movimentacoes
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = await _context.Movimentacoes
                .Include(m => m.Conta)
                .Include(m => m.ContaFinanceira)
                .Include(m => m.Usuario)
                .OrderByDescending(c => c.DataMovimentacao)
                .ToListAsync();

            ViewBag.ContasFinanceiras = await _context.ContasFinanceiras
                .OrderBy(c => c.Nome)
                .ToListAsync();

            return View(applicationDbContext);
        }

        // GET: Filtro
        public async Task<IActionResult> Filtro(int? contaFinanceiraId)
        {


            // Listar todas as movimentações do banco
            List<Movimentacao> movimentacoes = await _context.Movimentacoes
                .Include(m => m.ContaFinanceira)
                .Include(m => m.Conta)
                .ToListAsync();

            // Se o usuário selecionou uma conta financeira, filtrar por ela
            if (contaFinanceiraId.HasValue)
            {
                movimentacoes = await _context.Movimentacoes
                    .Include(m => m.ContaFinanceira)
                    .Include(m => m.Conta)
                    .Where(m => m.ContaFinanceiraId == contaFinanceiraId.Value)
                    .ToListAsync();
            }

            // Preenche o dropdown com todas as contas financeiras
            ViewBag.ContasFinanceiras = await _context.ContasFinanceiras
                .OrderBy(c => c.Nome)
                .ToListAsync();
            return View("Index", movimentacoes);
        }

        // GET: Movimentacoes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movimentacao = await _context.Movimentacoes
                .Include(m => m.Conta)
                .Include(m => m.ContaFinanceira)
                .Include(m => m.Usuario)
                .FirstOrDefaultAsync(m => m.MovimentacaoId == id);
            if (movimentacao == null)
            {
                return NotFound();
            }

            return View(movimentacao);
        }

        // GET: Movimentacoes/Create
        public IActionResult Create()
        {
            ViewData["ContaId"] = new SelectList(_context.Contas, "ContaId", "Nome");
            ViewData["ContaFinanceiraId"] = new SelectList(_context.ContasFinanceiras, "ContaFinanceiraId", "Nome");
            ViewData["UsuarioId"] = new SelectList(_context.Users, "Id", "Id");
            return View();
        }

        // POST: Movimentacoes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MovimentacaoId,DataMovimentacao,ContaFinanceiraId,ContaId,UsuarioId")] Movimentacao movimentacao)
        {
            if (ModelState.IsValid)
            {
                movimentacao.DataMovimentacao = DateTime.Now;
                movimentacao.UsuarioId = _signInManager.UserManager.GetUserId(User);

                var conta = _context.Contas.FirstOrDefault(p => p.ContaId == movimentacao.ContaId);
                var contaFinanceira = await _context.ContasFinanceiras.FirstOrDefaultAsync(cf => cf.ContaFinanceiraId == movimentacao.ContaFinanceiraId);

                if (conta.TipoContaId == 2)
                {
                    contaFinanceira.Saldo += conta.Valor;
                }
                else if (conta.TipoContaId == 1)
                {
                    if (contaFinanceira.Saldo >= conta.Valor)
                    {
                        contaFinanceira.Saldo -= conta.Valor;
                    }
                    else
                    {
                        ViewData["Alerta"] = "O saldo da conta " + contaFinanceira.Nome + "(" + contaFinanceira.Saldo + ")" + " não é suficiente para realizar o pagamento.";
                        ViewData["ContaId"] = new SelectList(_context.Contas, "ContaId", "Nome", movimentacao.ContaId);
                        ViewData["ContaFinanceiraId"] = new SelectList(_context.ContasFinanceiras, "ContaFinanceiraId", "Nome", movimentacao.ContaFinanceiraId);
                        ViewData["UsuarioId"] = new SelectList(_context.Users, "Id", "Email", movimentacao.UsuarioId);
                        return View(movimentacao);
                    }
                }
                conta.Pago = true;
                _context.Add(movimentacao);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ContaId"] = new SelectList(_context.Contas, "ContaId", "Nome", movimentacao.ContaId);
            ViewData["ContaFinanceiraId"] = new SelectList(_context.ContasFinanceiras, "ContaFinanceiraId", "Nome", movimentacao.ContaFinanceiraId);
            ViewData["UsuarioId"] = new SelectList(_context.Users, "Id", "Email", movimentacao.UsuarioId);
            return View(movimentacao);
        }

        // GET: Movimentacoes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movimentacao = await _context.Movimentacoes.FindAsync(id);
            if (movimentacao == null)
            {
                return NotFound();
            }
            ViewData["ContaId"] = new SelectList(_context.Contas, "ContaId", "Nome", movimentacao.ContaId);
            ViewData["ContaFinanceiraId"] = new SelectList(_context.ContasFinanceiras, "ContaFinanceiraId", "Nome", movimentacao.ContaFinanceiraId);
            ViewData["UsuarioId"] = new SelectList(_context.Users, "Id", "Id", movimentacao.UsuarioId);
            return View(movimentacao);
        }

        // POST: Movimentacoes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MovimentacaoId,DataMovimentacao,ContaFinanceiraId,ContaId,UsuarioId")] Movimentacao movimentacao)
        {
            if (id != movimentacao.MovimentacaoId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(movimentacao);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MovimentacaoExists(movimentacao.MovimentacaoId))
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
            ViewData["ContaId"] = new SelectList(_context.Contas, "ContaId", "Nome", movimentacao.ContaId);
            ViewData["ContaFinanceiraId"] = new SelectList(_context.ContasFinanceiras, "ContaFinanceiraId", "Nome", movimentacao.ContaFinanceiraId);
            ViewData["UsuarioId"] = new SelectList(_context.Users, "Id", "Id", movimentacao.UsuarioId);
            return View(movimentacao);
        }

        // GET: Movimentacoes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movimentacao = await _context.Movimentacoes
                .Include(m => m.Conta)
                .Include(m => m.ContaFinanceira)
                .Include(m => m.Usuario)
                .FirstOrDefaultAsync(m => m.MovimentacaoId == id);
            if (movimentacao == null)
            {
                return NotFound();
            }

            return View(movimentacao);
        }

        // POST: Movimentacoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movimentacao = await _context.Movimentacoes.FindAsync(id);
            if (movimentacao != null)
            {
                _context.Movimentacoes.Remove(movimentacao);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MovimentacaoExists(int id)
        {
            return _context.Movimentacoes.Any(e => e.MovimentacaoId == id);
        }
    }
}
