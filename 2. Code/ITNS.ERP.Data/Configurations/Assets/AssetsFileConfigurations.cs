using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class AssetsFileConfigurations : EntityTypeConfiguration<AssetsFile>
    {
        public AssetsFileConfigurations()
        {
            this.ToTable("Tb_AssetsFile");
            this.HasKey<int>(m => m.Id);

            this.HasRequired(a => a.Assets)
                 .WithMany(a => a.AssetsFile)
                 .HasForeignKey(a => a.AssetsId_FK);

            this.Property(u => u.Name).IsRequired();
            this.Property(u => u.IsXML).IsRequired();
            this.Property(u => u.IsDown).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
