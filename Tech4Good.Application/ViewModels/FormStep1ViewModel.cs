using Tech4Good.Domain.Entities;

namespace Tech4Good
{
    namespace Application
    {
        namespace ViewModels
        {
            public class FormStep1ViewModels
            {
                public int Id { get; set; }
                public int OrgId { get; set; }
                public string BeneficiaryName { get; set; } = string.Empty;
            }
        }
    }
}