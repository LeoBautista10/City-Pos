using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_CanalPagoBancoConfiguration : EntityTypeConfiguration<CreCanalPagoBanco>
    {
        public Cre_CanalPagoBancoConfiguration() {

            this.ToTable("Tb_Cre_CanalPagoBanco");

            this.HasKey(m => m.Id);


            this.Property(c => c.BankId_FK).IsRequired();
            this.Property(c => c.CanalPagoEnum).IsRequired();


            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();

        }
    }
}
