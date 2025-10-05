using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tech4Good
{
    namespace Domain
    {
        namespace Entities
        {
            public class Organizacao
            {
                [Key]
                public int Id { get; set; }
                public string Nome { get; set; } = string.Empty;

                [ForeignKey(nameof(OrganizacaoTipo))]
                public int TipoId { get; set; }
                public OrganizacaoTipo? OrganizacaoTipo { get; set; }
            }
        }
    }
}