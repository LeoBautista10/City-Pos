using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    public class Cre_MoffinLogConfiguration : EntityTypeConfiguration<Cre_MoffinLog>
    {
        public Cre_MoffinLogConfiguration() {

            this.ToTable("Tb_Cre_MoffinLog");

            this.HasKey(m => m.Id);


            this.Property(c => c.Info).IsRequired();
            this.Property(c => c.Fecha).IsRequired();


            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
