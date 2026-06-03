using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class Logistic_FileConfigurations : EntityTypeConfiguration<Logistic_File>
    {
        public Logistic_FileConfigurations()
        {
            this.ToTable("Tb_LO_LogisticFile");
            this.HasKey<int>(m => m.Id);

            this.HasRequired(a => a.Logistic)
                 .WithMany(a => a.Logistic_Files)
                 .HasForeignKey(a => a.Log_LogisticId_FK);

            this.HasRequired(a => a.TypeFile)
                 .WithMany(a => a.Logistic_Files)
                 .HasForeignKey(a => a.Cat_TypeFileId_FK);

            this.Property(u => u.Name).IsRequired();
            this.Property(u => u.Comment).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
