using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class SAT_TypeDocumentConfiguration : EntityTypeConfiguration<SAT_TypeDocument>
    {
        public SAT_TypeDocumentConfiguration()
        {
            this.ToTable("Tb_Sys_SAT_TypeDocument");
            this.HasKey(m => m.Id);
            this.HasIndex(m => m.Code).IsUnique();
             
            this.Property(u => u.Code).IsRequired().HasMaxLength(20);
            this.Property(u => u.Name).IsRequired().HasMaxLength(120);
            this.Property(u => u.Active).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
