using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_ReferenciasConfiguration : EntityTypeConfiguration<CreReferencias>
    {
        public Cre_ReferenciasConfiguration() {

            this.ToTable("Tb_Cre_Referencias");

            this.HasKey(m => m.Id);

            this.HasRequired(s => s.Cliente)
            .WithMany(c => c.Referencias)
            .HasForeignKey(s => s.ClienteId_FK);

            this.HasOptional(m => m.City)
                .WithMany(m => m.CreditCustomerReference)
                .HasForeignKey(m => m.Cat_CityId_FK);


            this.Property(c => c.Nombre).IsRequired().HasMaxLength(100);
            this.Property(c => c.ApPaterno).IsRequired().HasMaxLength(500);
            this.Property(c => c.ApMaterno).IsRequired().HasMaxLength(500);
            this.Property(c => c.Email).IsOptional().HasMaxLength(100);
            this.Property(c => c.Telefono).IsRequired().HasMaxLength(20);

            this.Property(c => c.Activo).IsRequired();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
