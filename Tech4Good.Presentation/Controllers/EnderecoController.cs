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
            public class EnderecoController(ILogger<EnderecoController> logger, ApplicationDbContext context) : Controller
            {
                private readonly ILogger<EnderecoController> _logger = logger;
                private readonly ApplicationDbContext _context = context;

                public async Task<IActionResult> Index()
                {
                    var lista = await _context.Endereco.Include(e => e.Beneficiario).ToListAsync();
                    return View(lista);
                }

                public async Task<IActionResult> Details(int? id)
                {
                    if (id == null) return NotFound();
                    var endereco = await _context.Endereco.Include(e => e.Beneficiario).FirstOrDefaultAsync(e => e.Id == id);
                    if (endereco == null) return NotFound();
                    return View(endereco);
                }

                public async Task<IActionResult> Create()
                {
                    ViewData["BeneficiarioId"] = new SelectList(await _context.Beneficiario.ToListAsync(), "Id", "Nome");
                    return View();
                }

                [HttpPost]
                [ValidateAntiForgeryToken]
                public async Task<IActionResult> Create(Endereco endereco)
                {
                    if (ModelState.IsValid)
                    {
                        _context.Endereco.Add(endereco);
                        await _context.SaveChangesAsync();
                        return RedirectToAction(nameof(Index));
                    }
                    ViewData["BeneficiarioId"] = new SelectList(await _context.Beneficiario.ToListAsync(), "Id", "Nome", endereco.BeneficiarioId);
                    return View(endereco);
                }

                public async Task<IActionResult> Edit(int? id)
                {
                    if (id == null) return NotFound();
                    var endereco = await _context.Endereco.FindAsync(id);
                    if (endereco == null) return NotFound();

                    ViewData["BeneficiarioId"] = new SelectList(await _context.Beneficiario.ToListAsync(), "Id", "Nome", endereco.BeneficiarioId);
                    return View(endereco);
                }

                [HttpPost]
                [ValidateAntiForgeryToken]
                public async Task<IActionResult> Edit(int id, Endereco endereco)
                {
                    if (id != endereco.Id) return NotFound();
                    if (ModelState.IsValid)
                    {
                        try
                        {
                            _context.Update(endereco);
                            await _context.SaveChangesAsync();
                        }
                        catch (DbUpdateConcurrencyException)
                        {
                            if (!_context.Endereco.Any(e => e.Id == id)) return NotFound();
                            throw;
                        }
                        return RedirectToAction(nameof(Index));
                    }
                    ViewData["BeneficiarioId"] = new SelectList(await _context.Beneficiario.ToListAsync(), "Id", "Nome", endereco.BeneficiarioId);
                    return View(endereco);
                }

                public async Task<IActionResult> Delete(int? id)
                {
                    if (id == null) return NotFound();
                    var endereco = await _context.Endereco.Include(e => e.Beneficiario).FirstOrDefaultAsync(e => e.Id == id);
                    if (endereco == null) return NotFound();
                    return View(endereco);
                }

                [HttpPost, ActionName("Delete")]
                [ValidateAntiForgeryToken]
                public async Task<IActionResult> DeleteConfirmed(int id)
                {
                    var endereco = await _context.Endereco.FindAsync(id);
                    _context.Endereco.Remove(endereco!);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }

                [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
                public IActionResult Error() => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
            }
        }
    }
}