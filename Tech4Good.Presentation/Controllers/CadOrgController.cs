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
            public class CadOrgController(ILogger<CadOrgController> logger, ApplicationDbContext context) : Controller
            {
                private readonly ILogger<CadOrgController> _logger = logger;

                private readonly ApplicationDbContext _context = context;
                public async Task<IActionResult> Index()
                {
                    var lista = await _context.Organizacao.Include(o => o.OrganizacaoTipo).ToListAsync();
                    return View(lista);
                }

                public async Task<IActionResult> Create()
                {
                    ViewData["TipoId"] = new SelectList(await _context.OrganizacaoTipo.ToListAsync(), "Id", "Descricao");
                    return View();
                }

                [HttpPost]
                [ValidateAntiForgeryToken]
                public async Task<IActionResult> Create(Organizacao org)
                {
                    if (ModelState.IsValid)
                    {
                        _context.Add(org);
                        await _context.SaveChangesAsync();
                        return RedirectToAction(nameof(Index));
                    }

                    ViewData["TipoId"] = new SelectList(await _context.OrganizacaoTipo.ToListAsync(), "Id", "Descricao", org.TipoId);
                    return View(org);
                }

                public async Task<IActionResult> Edit(int? id)
                {
                    if (id == null) return NotFound();

                    var org = await _context.Organizacao.FindAsync(id);
                    if (org == null) return NotFound();

                    ViewData["TipoId"] = new SelectList(await _context.OrganizacaoTipo.ToListAsync(), "Id", "Descricao", org.TipoId);
                    return View(org);
                }

                [HttpPost]
                [ValidateAntiForgeryToken]
                public async Task<IActionResult> Edit(int id, Organizacao org)
                {
                    if (id != org.Id) return NotFound();

                    if (ModelState.IsValid)
                    {
                        _context.Update(org);
                        await _context.SaveChangesAsync();
                        return RedirectToAction(nameof(Index));
                    }

                    ViewData["TipoId"] = new SelectList(await _context.OrganizacaoTipo.ToListAsync(), "Id", "Descricao", org.TipoId);
                    return View(org);
                }

                public async Task<IActionResult> Details(int? id)
                {
                    if (id == null) return NotFound();

                    var org = await _context.Organizacao
                        .Include(o => o.OrganizacaoTipo)
                        .FirstOrDefaultAsync(o => o.Id == id);

                    if (org == null) return NotFound();

                    return View(org);
                }

                public async Task<IActionResult> Delete(int? id)
                {
                    if (id == null) return NotFound();

                    var org = await _context.Organizacao
                        .Include(o => o.OrganizacaoTipo)
                        .FirstOrDefaultAsync(o => o.Id == id);

                    if (org == null) return NotFound();

                    return View(org);
                }

                [HttpPost, ActionName("Delete")]
                [ValidateAntiForgeryToken]
                public async Task<IActionResult> DeleteConfirmed(int id)
                {
                    var org = await _context.Organizacao.FindAsync(id);
                    _context.Organizacao.Remove(org!);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }

                [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
                public IActionResult Error() => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
            }
        }
    }
}