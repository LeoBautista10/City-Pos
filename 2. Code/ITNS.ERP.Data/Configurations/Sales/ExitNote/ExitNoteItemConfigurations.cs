using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
  public  class ExitNoteItemConfigurations : EntityTypeConfiguration<ExitNoteItem>
    {
        public ExitNoteItemConfigurations()
        {
            this.ToTable("Tb_SA_ExitNoteItem");
            this.HasKey(m => m.Id);

            
            this.HasRequired(s => s.SaleItem)
                 .WithMany(c => c.ExitNoteItem)
                 .HasForeignKey(c => c.Sa_SaleItemId_FK);

            this.HasOptional(s => s.CompanyDevices)
                 .WithMany(c => c.ExitNoteItem)
                 .HasForeignKey(c => c.WeighingMachineId_FK);

            this.Property(c => c.Index).IsRequired();
            this.Property(c => c.NetWeight).IsRequired().HasPrecision(18,4);
            this.Property(c => c.Tara).IsOptional().HasPrecision(18, 4);
            this.Property(c => c.TotalWeight).IsRequired().HasPrecision(18, 4);
            this.Property(c => c.Completed).IsRequired();
            this.Property(c => c.UnitPrice).IsOptional().HasPrecision(18, 6);
            this.Property(c => c.FileNetWeigth).IsOptional().HasMaxLength(500);
            this.Property(c => c.FileTare).IsOptional().HasMaxLength(500);
            this.Property(c => c.Comments).IsOptional().HasMaxLength(500);

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
