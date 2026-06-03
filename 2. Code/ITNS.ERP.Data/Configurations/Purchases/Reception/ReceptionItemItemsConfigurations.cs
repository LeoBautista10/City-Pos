using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class ReceptionItemItemsConfigurations : EntityTypeConfiguration<ReceptionItemItems>
    {
        public ReceptionItemItemsConfigurations()
        {
            this.ToTable("Tb_RE_ReceptionItemItems");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.ReceptionItem)
                .WithMany(a => a.ReceptionItemItems)
                .HasForeignKey(a => a.RE_ReceptionItemId_FK);

            this.HasOptional(s => s.CompanyDevices)
                 .WithMany(c => c.ReceptionItemItems)
                 .HasForeignKey(c => c.WeighingMachineId_FK);

            this.Property(a => a.Index).IsRequired();
            this.Property(a => a.NetWeight).IsRequired().HasPrecision(18, 6);
            this.Property(a => a.Tara).IsOptional().HasPrecision(18, 6);
            this.Property(a => a.TotalWeight).IsOptional().HasPrecision(18, 6);
            this.Property(a => a.Completed).IsRequired();
            this.Property(a => a.UnitCost).IsOptional().HasPrecision(18, 6);
            this.Property(a => a.IsItPaidInCash).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
