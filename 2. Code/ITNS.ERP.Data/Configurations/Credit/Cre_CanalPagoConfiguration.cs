using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_CanalPagoConfiguration : EntityTypeConfiguration<CreCanalPago>
    {
        public Cre_CanalPagoConfiguration() {

            this.ToTable("Tb_Cre_CanalPago");

            this.HasKey(m => m.Id);


            this.Property(c => c.Nombre).IsRequired().HasMaxLength(100);
            this.Property(c => c.Descripcion).IsRequired().HasMaxLength(100);

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();



        }
    }
}
