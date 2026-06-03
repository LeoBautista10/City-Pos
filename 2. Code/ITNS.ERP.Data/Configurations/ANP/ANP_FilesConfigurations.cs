using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class ANP_FilesConfigurations : EntityTypeConfiguration<ANP_Files>
    {
        public ANP_FilesConfigurations()
        {
            this.ToTable("Tb_ANP_ApprovalNewProducts_File");
            this.HasKey<int>(m => m.Id);


            this.HasRequired(c => c.ANP)
                        .WithMany(c => c.ANP_Files)
                        .HasForeignKey(c => c.ANP_ApprovalNewProductsId_FK);

            this.Property(m => m.Department).IsRequired();
            this.Property(m => m.Name).IsRequired().HasMaxLength(300);

            this.Property(m => m.Created_User).IsRequired();
            this.Property(m => m.Created_Date).IsRequired();
            this.Property(m => m.Modified_User).IsOptional();
            this.Property(m => m.Modified_Date).IsOptional();
        }
    }
}
