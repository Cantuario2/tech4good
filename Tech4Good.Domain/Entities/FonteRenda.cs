using System.ComponentModel.DataAnnotations;

namespace Tech4Good
{
    namespace Domain
    {
        namespace Entities
        {
            public class FonteRenda
            {
                [Key]
                public int Id { get; set; }
                public string Descricao { get; set; } = string.Empty;
            }
        }
    }
}