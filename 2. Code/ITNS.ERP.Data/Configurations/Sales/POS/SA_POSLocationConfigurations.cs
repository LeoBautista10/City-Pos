using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class SA_POSLocationConfigurations : EntityTypeConfiguration<SA_POSLocation>
    {
        public SA_POSLocationConfigurations()
        {
            this.ToTable("Tb_SA_POSLocation");
            this.HasKey(m => m.SA_POSId_FK);

            this.Property(c => c.Longitud).IsOptional().HasMaxLength(300);
            this.Property(c => c.Latitud).IsOptional().HasMaxLength(300);
            this.Property(c => c.TrackingNumber).IsOptional().HasMaxLength(300);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
