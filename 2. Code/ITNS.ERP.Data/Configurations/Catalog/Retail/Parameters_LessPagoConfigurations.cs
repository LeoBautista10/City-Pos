using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    class Parameters_LessPagoConfigurations : EntityTypeConfiguration<Parameters_LessPago>
    {
        public Parameters_LessPagoConfigurations()
        {
            this.ToTable("Tb_Cat_Parameters_LessPago");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Company)
                .WithMany(a => a.Parameters_LessPago)
                .HasForeignKey(a => a.Cat_CompanyId_FK);



            this.Property(c => c.PercentageBySale).IsRequired().HasPrecision(18, 6);
            //this.Property(c => c.PadlockValue).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.OtherValue).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.NumberOfPadlock).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
