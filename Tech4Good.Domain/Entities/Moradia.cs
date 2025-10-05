using System.ComponentModel.DataAnnotations;

namespace Tech4Good
{
    namespace Domain
    {
        namespace Entities
        {
            public class Moradia
            {
                [Key]
                public int Id { get; set; }
                public string Descricao { get; set; } = string.Empty;
            }
        }
    }
}