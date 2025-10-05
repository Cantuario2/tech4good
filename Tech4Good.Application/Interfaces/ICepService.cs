using Tech4Good;
using Tech4Good.Application.ViewModels;

namespace Tech4Good
{
    namespace Application
    {
        namespace Interfaces
        {
            public interface ICepService
            {
                Task<CEPViewModel> GetCEP(string CEP);
            }
        }
    }
}
