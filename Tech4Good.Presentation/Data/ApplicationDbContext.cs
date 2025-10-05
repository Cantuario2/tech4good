using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Tech4Good.Domain.Entities;

namespace Tech4Good.Presentation.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
{
    public DbSet<Organizacao> Organizacao { get; set; }
    public DbSet<OrganizacaoTipo> OrganizacaoTipo { get; set; }
    public DbSet<Beneficiario> Beneficiario { get; set; }
    public DbSet<Endereco> Endereco { get; set; }
    public DbSet<Renda> Renda { get; set; }
    public DbSet<FonteRenda> FonteRenda { get; set; }
    public DbSet<Moradia> Moradia { get; set; }
    public DbSet<SocioEconomico> SocioEconomico { get; set; }

}
