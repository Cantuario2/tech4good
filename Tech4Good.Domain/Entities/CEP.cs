using System.ComponentModel.DataAnnotations;

namespace Tech4Good
{
    namespace Domain
    {
        namespace Entities
        {
            public class CEP
            {
                [Key]
                public int Id { get; set; }
                public int Cep { get; set; } = 0;
                public string Numero { get; set; } = string.Empty;
                public string Logradouro { get; set; } = string.Empty;
                public string Complemento { get; set; } = string.Empty;
                public string Unidade { get; set; } = string.Empty;
                public string Bairro { get; set; } = string.Empty;
                public string Localidade { get; set; } = string.Empty;
                public string Uf { get; set; } = string.Empty;
                public string Estado { get; set; } = string.Empty;
                public string Regiao { get; set; } = string.Empty;
                public string Ibge { get; set; } = string.Empty;
                public string Gia { get; set; } = string.Empty;
                public int Ddd { get; set; } = 0;
                public int Siafi { get; set; } = 0;
            }
        }
    }
}