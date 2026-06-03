using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations
{
    public class KPIS_ParametersConfigurations : EntityTypeConfiguration<KPIS_Parameters>
    {
        public KPIS_ParametersConfigurations()
        {
            this.ToTable("Tb_KPIS_Parameters");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                m.Year
                ,
                m.Cat_IndicatorId_FK
            });


            //this.HasRequired(a => a.KPIS_Areas)
            //    .WithMany(a => a.KPIS_Parameters)
            //    .HasForeignKey(a => a.KPIS_AreasId_FK);

            this.HasRequired(a => a.Company)
                .WithMany(a => a.KPIS_Parameters)
                .HasForeignKey(a => a.Cat_CompanyId_FK);

            this.HasRequired(a => a.Indicators)
                .WithMany(a => a.KPIS_Parameters)
                .HasForeignKey(a => a.Cat_IndicatorId_FK);

            this.Property(a => a.Year).IsRequired();
            this.Property(a=>a.Closed).IsRequired();
            

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
