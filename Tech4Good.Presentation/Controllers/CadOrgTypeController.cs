using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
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
            public class CadOrgTypeController(ILogger<CadOrgTypeController> logger, ApplicationDbContext context) : Controller
            {
                private readonly ILogger<CadOrgTypeController> _logger = logger;
                private readonly ApplicationDbContext _context = context;

                public async Task<IActionResult> Index()
                {
                    var lista = await _context.OrganizacaoTipo.ToListAsync();
                    return View(lista);
                }

                public IActionResult Create()
                {
                    return View();
                }

                [HttpPost]
                [ValidateAntiForgeryToken]
                public async Task<IActionResult> Create(OrganizacaoTipo orgTipo)
                {
                    if (ModelState.IsValid)
                    {
                        _context.Add(orgTipo);
                        await _context.SaveChangesAsync();
                        return RedirectToAction(nameof(Index));
                    }
                    return View(orgTipo);
                }

                public async Task<IActionResult> Edit(int? id)
                {
                    if (id == null) return NotFound();

                    var orgTipo = await _context.OrganizacaoTipo.FindAsync(id);
                    if (orgTipo == null) return NotFound();

                    return View(orgTipo);
                }

                [HttpPost]
                [ValidateAntiForgeryToken]
                public async Task<IActionResult> Edit(int id, OrganizacaoTipo orgTipo)
                {
                    if (id != orgTipo.Id) return NotFound();

                    if (ModelState.IsValid)
                    {
                        _context.Update(orgTipo);
                        await _context.SaveChangesAsync();
                        return RedirectToAction(nameof(Index));
                    }
                    return View(orgTipo);
                }

                public async Task<IActionResult> Delete(int? id)
                {
                    if (id == null) return NotFound();

                    var orgTipo = await _context.OrganizacaoTipo.FindAsync(id);
                    if (orgTipo == null) return NotFound();

                    return View(orgTipo);
                }

                [HttpPost, ActionName("Delete")]
                [ValidateAntiForgeryToken]
                public async Task<IActionResult> DeleteConfirmed(int id)
                {
                    var orgTipo = await _context.OrganizacaoTipo.FindAsync(id);
                    _context.OrganizacaoTipo.Remove(orgTipo!);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }

                public async Task<IActionResult> Details(int? id)
                {
                    if (id == null) return NotFound();

                    var orgTipo = await _context.OrganizacaoTipo.FirstOrDefaultAsync(o => o.Id == id);
                    if (orgTipo == null) return NotFound();

                    return View(orgTipo);
                }

                [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
                public IActionResult Error() => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
            }
        }
    }
}