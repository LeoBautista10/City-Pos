using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class SaleFilesConfigurations : EntityTypeConfiguration<SaleFiles>
    {
        public SaleFilesConfigurations()
        {
            this.ToTable("Tb_SA_SaleFiles");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Sale)
                .WithMany(a => a.SaleFiles)
                .HasForeignKey(a => a.SA_SaleId_FK);


            this.HasOptional(a => a.PickingList)
                .WithMany(a => a.SaleFiles)
                .HasForeignKey(a => a.PickingListId_FK);


            this.Property(c => c.Name).IsRequired();
            this.Property(c => c.Comments).IsOptional();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
