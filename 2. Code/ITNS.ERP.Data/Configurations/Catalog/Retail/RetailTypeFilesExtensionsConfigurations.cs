using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ITNS.ERP.Data.Configurations
{
    public class RetailTypeFilesExtensionsConfigurations : EntityTypeConfiguration<RetailTypeFilesExtensions>
    {
        public RetailTypeFilesExtensionsConfigurations()
        {
            this.ToTable("Tb_Cat_RetailTypeFilesExtensions");
            this.HasKey(m => m.Id);

            this.HasIndex(m => new
            {
                m.RetailTypeFilesId_FK,
                m.FileExtensionsId_FK
            }).IsUnique();

            this.HasRequired(m => m.RetailTypeFiles)
              .WithMany(m => m.RetailTypeFilesExtensions)
              .HasForeignKey(m => m.RetailTypeFilesId_FK);

            this.HasRequired(m => m.FileExtensions)
             .WithMany(m => m.RetailTypeFilesExtensions)
             .HasForeignKey(m => m.FileExtensionsId_FK);


            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
