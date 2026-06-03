using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_SafeUEMLogConfiguration : EntityTypeConfiguration<Cre_SafeUEMLog>
    {
        public Cre_SafeUEMLogConfiguration() {

            this.ToTable("Tb_Cre_SafeUEMLog");

            this.HasKey(m => m.Id);


            this.Property(c => c.Info).IsRequired().HasMaxLength(5000);
            this.Property(c => c.Fecha).IsRequired();


            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
