using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Tech4Good.Domain.Entities;
using Tech4Good.Presentation.Data;
using Tech4Good.Presentation.Models;

namespace Tech4Good
{
    namespace Presentation
    {
        namespace Controllers
        {
            public class BeneficiarioController(ILogger<BeneficiarioController> logger, ApplicationDbContext context) : Controller
            {
                private readonly ILogger<BeneficiarioController> _logger = logger;
                private readonly ApplicationDbContext _context = context;

                // GET: Index
                public async Task<IActionResult> Index()
                {
                    var lista = await _context.Beneficiario
                        .Include(b => b.Organizacao)
                        .Include(b => b.Endereco)
                        .OrderBy(b => b.Nome)
                        .ToListAsync();
                    return View(lista);
                }

                // GET: Details
                public async Task<IActionResult> Details(int? id)
                {
                    if (id == null) return NotFound();

                    var beneficiario = await _context.Beneficiario
                        .Include(b => b.Organizacao)
                        .Include(b => b.Endereco)
                        .FirstOrDefaultAsync(b => b.Id == id);

                    if (beneficiario == null) return NotFound();
                    return View(beneficiario);
                }

                // GET: Create (form combinado Beneficiario + Endereco)
                public async Task<IActionResult> Create()
                {
                    ViewData["OrgId"] = new SelectList(await _context.Organizacao.ToListAsync(), "Id", "Nome");
                    return View();
                }

                // POST: Create
                [HttpPost]
                [ValidateAntiForgeryToken]
                public async Task<IActionResult> Create(Beneficiario beneficiario, Endereco endereco)
                {
                    if (ModelState.IsValid)
                    {
                        // Salva beneficiario primeiro
                        _context.Beneficiario.Add(beneficiario);
                        await _context.SaveChangesAsync();

                        // associa e salva endereço
                        endereco.BeneficiarioId = beneficiario.Id;
                        _context.Endereco.Add(endereco);
                        await _context.SaveChangesAsync();

                        return RedirectToAction(nameof(Index));
                    }

                    ViewData["OrgId"] = new SelectList(await _context.Organizacao.ToListAsync(), "Id", "Nome", beneficiario.OrgId);
                    return View(beneficiario);
                }

                // GET: Edit (edita Beneficiario e Endereco juntos)
                public async Task<IActionResult> Edit(int? id)
                {
                    if (id == null) return NotFound();

                    var beneficiario = await _context.Beneficiario
                        .Include(b => b.Endereco)
                        .FirstOrDefaultAsync(b => b.Id == id);

                    if (beneficiario == null) return NotFound();

                    ViewData["OrgId"] = new SelectList(await _context.Organizacao.ToListAsync(), "Id", "Nome", beneficiario.OrgId);
                    return View(beneficiario);
                }

                // POST: Edit
                [HttpPost]
                [ValidateAntiForgeryToken]
                public async Task<IActionResult> Edit(int id, Beneficiario beneficiario, Endereco endereco)
                {
                    if (id != beneficiario.Id) return NotFound();

                    if (ModelState.IsValid)
                    {
                        try
                        {
                            // Atualiza beneficiario
                            _context.Update(beneficiario);
                            await _context.SaveChangesAsync();

                            // Atualiza/insere endereço
                            var existing = await _context.Endereco.FirstOrDefaultAsync(e => e.BeneficiarioId == beneficiario.Id);
                            if (existing == null)
                            {
                                endereco.BeneficiarioId = beneficiario.Id;
                                _context.Endereco.Add(endereco);
                            }
                            else
                            {
                                // preserva Id do endereço existente
                                endereco.Id = existing.Id;
                                endereco.BeneficiarioId = beneficiario.Id;
                                _context.Entry(existing).CurrentValues.SetValues(endereco);
                            }
                            await _context.SaveChangesAsync();
                        }
                        catch (DbUpdateConcurrencyException)
                        {
                            if (!BeneficiarioExists(beneficiario.Id)) return NotFound();
                            throw;
                        }
                        return RedirectToAction(nameof(Index));
                    }

                    ViewData["OrgId"] = new SelectList(await _context.Organizacao.ToListAsync(), "Id", "Nome", beneficiario.OrgId);
                    return View(beneficiario);
                }

                // GET: Delete
                public async Task<IActionResult> Delete(int? id)
                {
                    if (id == null) return NotFound();

                    var beneficiario = await _context.Beneficiario
                        .Include(b => b.Organizacao)
                        .Include(b => b.Endereco)
                        .FirstOrDefaultAsync(b => b.Id == id);

                    if (beneficiario == null) return NotFound();
                    return RedirectToAction("Index");
                }

                // POST: DeleteConfirmed
                [HttpPost, ActionName("Delete")]
                [ValidateAntiForgeryToken]
                public async Task<IActionResult> DeleteConfirmed(int id)
                {
                    var beneficiario = await _context.Beneficiario.Include(b => b.Endereco).FirstOrDefaultAsync(b => b.Id == id);
                    if (beneficiario == null) return NotFound();

                    // remove endereço (se existir) e depois beneficiario
                    if (beneficiario.Endereco != null)
                        _context.Endereco.Remove(beneficiario.Endereco);

                    _context.Beneficiario.Remove(beneficiario);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }

                private bool BeneficiarioExists(int id) => _context.Beneficiario.Any(e => e.Id == id);

                [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
                public IActionResult Error() => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
            }
        }
    }
}