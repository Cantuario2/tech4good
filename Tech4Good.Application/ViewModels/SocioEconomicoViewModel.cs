using Microsoft.AspNetCore.Mvc.Rendering;
using Tech4Good.Domain.Entities;

namespace Tech4Good
{
    namespace Application
    {
        namespace ViewModels
        {
            public class SocioEconomicoViewModel
            {
                public SocioEconomico SocioEconomico { get; set; } = new SocioEconomico();
                public IEnumerable<SelectListItem> RendaOptions { get; set; } = [];
                public IEnumerable<SelectListItem> FonteRendaOptions { get; set; } = [];
                public IEnumerable<SelectListItem> MoradiaOptions { get; set; } = [];
            }
        }
    }
}