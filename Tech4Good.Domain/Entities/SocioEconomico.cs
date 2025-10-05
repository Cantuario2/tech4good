using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tech4Good
{
    namespace Domain
    {
        namespace Entities
        {
            public class SocioEconomico
            {
                [Key]
                public int Id { get; set; }

                [ForeignKey(nameof(Renda))]
                public int RendaId { get; set; } = 5;

                [ForeignKey(nameof(FonteRenda))]
                public int FonteRendaId { get; set; } = 1;

                [ForeignKey(nameof(Moradia))]
                public int MoradiaId { get; set; } = 4;

                public int Vulnerabilidade { get; set; } = 3;

                // itens de insegurança alimentar (últimos 3 meses)
                public bool PreocupacaoAcabarComida { get; set; } = false;     // 1
                public bool AcabouComida { get; set; } = false;                // 2
                public bool AdultoUmaRefeicaoOuSemComer { get; set; } = false;// 3
                public bool CriancaUmaRefeicaoOuSemComer { get; set; } = false;// 4

                // termos e consentimento
                public bool TermoVeracidadeAceito { get; set; } = false;
                public bool TermoDadosAceito { get; set; } = false;

                // navegação
                public Renda? Renda { get; set; }
                public FonteRenda? FonteRenda { get; set; }
                public Moradia? Moradia { get; set; }

            }
        }
    }
}