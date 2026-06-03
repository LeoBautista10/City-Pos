
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class ComplementConfigurations : EntityTypeConfiguration<Complement>
    {
        public ComplementConfigurations()
        {
            this.ToTable("Tb_RE_Complement");
            this.HasKey(m => new { m.RE_ReceptionId_FK, m.PP_InvoiceId_FK });

            this.HasRequired(c => c.Reception)
                .WithMany(c => c.Complement)
                .HasForeignKey(c => c.RE_ReceptionId_FK);

            this.HasRequired(c => c.PPInvoice)
                .WithMany(c => c.Complements)
                .HasForeignKey(c => c.PP_InvoiceId_FK);
             
            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
