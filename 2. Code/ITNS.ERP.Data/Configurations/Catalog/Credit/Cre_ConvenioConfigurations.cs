using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class Cre_ConvenioConfigurations : EntityTypeConfiguration<Cre_Convenio>
    {
        public Cre_ConvenioConfigurations()
        {
            this.ToTable("Tb_Cre_Convenio");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                m.Cat_CompanyId_FK
              ,
                m.Code
            }).IsUnique();



            this.HasRequired(a => a.Company)
            .WithMany(a => a.Cre_Convenio)
            .HasForeignKey(a => a.Cat_CompanyId_FK);

            this.Property(c => c.CapitalTotalConvenio).IsOptional().HasPrecision(18, 6);
            this.Property(c => c.CapitalDisponibleConvenio).IsOptional().HasPrecision(18, 6);
            this.Property(c => c.CapitalConvenioFraude).IsOptional().HasPrecision(18, 6);
            this.Property(c => c.CapitalConvenioEnCreditos).IsOptional().HasPrecision(18, 6);

            this.Property(u => u.Code).IsRequired().HasMaxLength(20);
            this.Property(u => u.Name).IsRequired().HasMaxLength(300);
            this.Property(u => u.Description).IsOptional().HasMaxLength(300);
            this.Property(u => u.Active).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();

        }
    }
}
