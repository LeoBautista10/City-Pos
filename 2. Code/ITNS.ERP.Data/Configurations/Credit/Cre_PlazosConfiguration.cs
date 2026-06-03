using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_PlazosConfiguration : EntityTypeConfiguration<CrePlazos>
    {
        public Cre_PlazosConfiguration() {

            this.ToTable("Tb_Cre_Plazos");

            this.HasKey(m => m.Id);

            this.HasRequired(s => s.Credito)
            .WithMany(c => c.CrePlazos)
            .HasForeignKey(s => s.CreditoId_FK);


            this.Property(c => c.SemanasPlazo).IsRequired();
            this.Property(c => c.InteresOrdinarioAnual).IsOptional();



            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();

        }
    }
}
