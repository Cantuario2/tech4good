using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Tech4Good.Application.ViewModels;
using Tech4Good.Domain.Entities;
using Tech4Good.Presentation.Data;
using Tech4Good.Presentation.Models;

namespace Tech4Good
{
    namespace Presentation
    {
        namespace Controllers
        {
            public class CadSocEconController(ILogger<CadSocEconController> logger, ApplicationDbContext context) : Controller
            {
                private readonly ILogger<CadSocEconController> _logger = logger;
                private readonly ApplicationDbContext _context = context;

                // GET: SocioEconomico/Create?beneficiaryId=123
                public async Task<IActionResult> Create(int? beneficiaryId, string returnAction = "Index", string returnController = "Beneficiarios")
                {
                    var vm = await BuildVmAsync(new SocioEconomico());
                    ViewData["BeneficiaryId"] = beneficiaryId;
                    ViewData["ReturnAction"] = returnAction;
                    ViewData["ReturnController"] = returnController;
                    return View("CreateEdit", vm);
                }

                // POST: SocioEconomico/Create
                [HttpPost]
                [ValidateAntiForgeryToken]
                public async Task<IActionResult> Create(SocioEconomicoViewModel vm, int? beneficiaryId, string returnAction = "Index", string returnController = "Beneficiarios")
                {
                    // validações de termos obrigatórios
                    if (!vm.SocioEconomico.TermoVeracidadeAceito)
                        ModelState.AddModelError("SocioEconomico.TermoVeracidadeAceito", "É necessário aceitar a declaração de veracidade.");

                    if (!vm.SocioEconomico.TermoDadosAceito)
                        ModelState.AddModelError("SocioEconomico.TermoDadosAceito", "É necessário autorizar o uso dos dados.");

                    if (!ModelState.IsValid)
                    {
                        vm = await BuildVmAsync(vm.SocioEconomico);
                        ViewData["BeneficiaryId"] = beneficiaryId;
                        ViewData["ReturnAction"] = returnAction;
                        ViewData["ReturnController"] = returnController;
                        return View("CreateEdit", vm);
                    }

                    // Se for necessário vincular ao beneficiário, ajuste aqui (ex.: salvar BeneficiarioId no SocioEconomico)
                    _context.SocioEconomico.Add(vm.SocioEconomico);
                    await _context.SaveChangesAsync();

                    return RedirectToAction(returnAction, returnController);
                }

                // GET: SocioEconomico/Edit/5?returnAction=Index&returnController=Beneficiarios
                public async Task<IActionResult> Edit(int? id, string returnAction = "Index", string returnController = "Beneficiario")
                {
                    if (id == null) return NotFound();

                    var item = await _context.SocioEconomico.FindAsync(id.Value);
                    if (item == null)
                    {
                        var vm = await BuildVmAsync(item);
                        ViewData["ReturnAction"] = returnAction;
                        ViewData["ReturnController"] = returnController;
                        return View("CreateEdit", vm);
                    }
                    else
                    {
                        item = await _context.SocioEconomico
                        .Include(s => s.Renda)
                        .Include(s => s.FonteRenda)
                        .Include(s => s.Moradia)
                        .FirstOrDefaultAsync(s => s.Id == id.Value);

                        return View("Index", item);
                    }
                }

                // POST: SocioEconomico/Edit/5
                [HttpPost]
                [ValidateAntiForgeryToken]
                public async Task<IActionResult> Edit(int id, SocioEconomicoViewModel vm, string returnAction = "Index", string returnController = "Beneficiario")
                {
                    //if (id != vm.SocioEconomico.Id) return NotFound();

                    if (!vm.SocioEconomico.TermoVeracidadeAceito)
                        ModelState.AddModelError("SocioEconomico.TermoVeracidadeAceito", "É necessário aceitar a declaração de veracidade.");

                    if (!vm.SocioEconomico.TermoDadosAceito)
                        ModelState.AddModelError("SocioEconomico.TermoDadosAceito", "É necessário autorizar o uso dos dados.");

                    if (!ModelState.IsValid)
                    {
                        vm = await BuildVmAsync(vm.SocioEconomico);
                        ViewData["ReturnAction"] = returnAction;
                        ViewData["ReturnController"] = returnController;
                        return View("CreateEdit", vm);
                    }

                    try
                    {
                        _context.Update(vm.SocioEconomico);
                        await _context.SaveChangesAsync();
                    }
                    catch (DbUpdateConcurrencyException)
                    {
                        if (!await _context.SocioEconomico.AnyAsync(e => e.Id == vm.SocioEconomico.Id))
                            return NotFound();
                        throw;
                    }

                    return RedirectToAction(returnAction, returnController);
                }

                // GET: SocioEconomico/Details/5
                public async Task<IActionResult> Details(int? id)
                {
                    if (id == null) return NotFound();

                    var item = await _context.SocioEconomico
                        .Include(s => s.Renda)
                        .Include(s => s.FonteRenda)
                        .Include(s => s.Moradia)
                        .FirstOrDefaultAsync(s => s.Id == id.Value);

                    if (item == null) return NotFound();
                    return View(item);
                }

                // GET: SocioEconomico/Delete/5
                public async Task<IActionResult> Delete(int? id, string returnAction = "Index", string returnController = "Beneficiarios")
                {
                    if (id == null) return NotFound();

                    var item = await _context.SocioEconomico
                        .Include(s => s.Renda)
                        .Include(s => s.FonteRenda)
                        .Include(s => s.Moradia)
                        .FirstOrDefaultAsync(s => s.Id == id.Value);

                    if (item == null) return NotFound();

                    ViewData["ReturnAction"] = returnAction;
                    ViewData["ReturnController"] = returnController;
                    return View(item);
                }

                // POST: SocioEconomico/Delete/5
                [HttpPost, ActionName("Delete")]
                [ValidateAntiForgeryToken]
                public async Task<IActionResult> DeleteConfirmed(int id, string returnAction = "Index", string returnController = "Beneficiarios")
                {
                    var item = await _context.SocioEconomico.FindAsync(id);
                    if (item != null)
                    {
                        _context.SocioEconomico.Remove(item);
                        await _context.SaveChangesAsync();
                    }
                    return RedirectToAction(returnAction, returnController);
                }

                // Helper: monta ViewModel com listas de seleção
                private async Task<SocioEconomicoViewModel> BuildVmAsync(SocioEconomico? model = null)
                {
                    var renda = await _context.Renda.OrderBy(r => r.Descricao).ToListAsync();
                    var fontes = await _context.FonteRenda.OrderBy(f => f.Descricao).ToListAsync();
                    var moradias = await _context.Moradia.OrderBy(m => m.Descricao).ToListAsync();

                    return new SocioEconomicoViewModel
                    {
                        SocioEconomico = model ?? new SocioEconomico(),
                        RendaOptions = renda.Select(r => new SelectListItem(r.Descricao, r.Id.ToString())).ToList(),
                        FonteRendaOptions = fontes.Select(f => new SelectListItem(f.Descricao, f.Id.ToString())).ToList(),
                        MoradiaOptions = moradias.Select(m => new SelectListItem(m.Descricao, m.Id.ToString())).ToList()
                    };
                }

                [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
                public IActionResult Error() => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
            }
        }
    }
}