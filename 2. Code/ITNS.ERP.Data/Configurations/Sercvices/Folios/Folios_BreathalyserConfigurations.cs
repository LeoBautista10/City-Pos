using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
   public class Folios_BreathalyserConfigurations : EntityTypeConfiguration<Folios_Breathalyser>
    {
        public Folios_BreathalyserConfigurations()
        {
            this.ToTable("Tb_Sv_Folios_Breathalyser");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Folios)
                .WithMany(a => a.Folios_Breathalyser)
                .HasForeignKey(a => a.FolioId_FK);

            this.HasRequired(a => a.Warehouse_LotItem)
                .WithMany(a => a.Folios_Breathalyser)
                .HasForeignKey(a => a.WarehouseLotItemId_FK);


            this.Property(u => u.Status).IsRequired();
            this.Property(u => u.NoSerie).IsRequired().HasMaxLength(120);
            this.Property(u => u.Model).IsRequired().HasMaxLength(120);
            this.Property(u => u.DischargeDate).IsRequired();
            this.Property(u => u.ReleaseDate).IsOptional();
            this.Property(u => u.Comments).IsOptional().HasMaxLength(120);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
