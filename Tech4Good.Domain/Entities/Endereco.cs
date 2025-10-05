using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tech4Good
{
    namespace Domain
    {
        namespace Entities
        {
            public class Endereco
            {
                [Key]
                public int Id { get; set; }

                [ForeignKey(nameof(Beneficiario))]
                public int BeneficiarioId { get; set; }
                public Beneficiario? Beneficiario { get; set; }

                public string Rua { get; set; } = string.Empty;
                public string Numero { get; set; } = string.Empty;
                public string Complemento { get; set; } = string.Empty;
                public string Bairro { get; set; } = string.Empty;
                public string CEP { get; set; } = string.Empty;
                public string Cidade { get; set; } = string.Empty;
                public string UF { get; set; } = string.Empty;
                public string Pais { get; set; } = string.Empty;
            }
        }
    }
}