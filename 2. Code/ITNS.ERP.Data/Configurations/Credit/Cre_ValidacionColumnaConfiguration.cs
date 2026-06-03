using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_ValidacionColumnaConfiguration : EntityTypeConfiguration<CreValidacionColumna>
    {
        public Cre_ValidacionColumnaConfiguration() {

            this.ToTable("Tb_Cre_ValidacionColumna");

            this.HasKey(m => m.Id);


            this.Property(c => c.TipoValidacion).IsRequired();
            this.Property(c => c.Columna).IsRequired().HasMaxLength(10);
            this.Property(c => c.Contexto).IsRequired().HasMaxLength(150);



            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();

        }
    }
}
