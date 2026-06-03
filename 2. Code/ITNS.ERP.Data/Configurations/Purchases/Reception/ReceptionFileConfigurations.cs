using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class ReceptionFileConfigurations : EntityTypeConfiguration<ReceptionFile>
    {
        public ReceptionFileConfigurations()
        {
            this.ToTable("Tb_RE_ReceptionFile");
            this.HasKey(m => m.Id); 
             
            this.HasRequired(a => a.ReceptionItem)
                .WithMany(a => a.ReceptionFile)
                .HasForeignKey(a => a.RE_ReceptionId_FK); 
             
            this.Property(u => u.Name).IsRequired();
            this.Property(u => u.Active).IsRequired();
            this.Property(u => u.Type).IsRequired();


            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}