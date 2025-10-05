using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tech4Good
{
    namespace Domain
    {
        namespace Entities
        {
            public class Beneficiario
            {
                [Key]
                public int Id { get; set; }

                [ForeignKey(nameof(Organizacao))]
                public int OrgId { get; set; }
                public Organizacao? Organizacao { get; set; }

                public string Nome { get; set; } = string.Empty;
                public string CPF { get; set; } = string.Empty;
                public DateTime Nascimento { get; set; } = DateTime.UtcNow;
                public char Genero { get; set; } = 'M';

                public string Telefone { get; set; } = string.Empty;
                public string Email { get; set; } = string.Empty;
                public string PessoasNaCasa { get; set; } = string.Empty;
                public string CriancasNaCasa { get; set; } = string.Empty;
                public string AdolescentesNaCasa { get; set; } = string.Empty;
                public string IdososNaCasa { get; set; } = string.Empty;
                public string DeficientesNaCasa { get; set; } = string.Empty;
                public Endereco? Endereco { get; set; }
            }
        }
    }
}