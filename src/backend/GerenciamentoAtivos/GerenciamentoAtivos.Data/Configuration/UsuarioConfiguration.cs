using GerenciamentoAtivos.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GerenciamentoAtivos.Data.Configuration
{
    public class UsuarioConfiguration : BaseConfiguration<Usuario>
    {
        public void Configure(EntityTypeBuilder<Usuario> builder)
        {
            builder.ToTable("Usuarios");

            builder.HasKey(u => u.Id);

            builder.Property(u => u.Nome)
                .IsRequired()
                .HasMaxLength(150);
            
            builder.Property(u => u.Email)
                .IsRequired()
                .HasMaxLength(200);
            
            builder.HasIndex(u => u.Email)
                .IsUnique();
            
            builder.Property(u => u.SenhaHash)
                .IsRequired();
            
            builder.Property(u => u.TwoFactorSecret)
                .HasMaxLength(100);
        }
    }
}
