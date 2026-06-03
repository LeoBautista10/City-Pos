using ITNS.ERP.Model;

using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_MetaMapReferenciaConfiguration : EntityTypeConfiguration<Cre_MetaMapReferencia>
    {
        public Cre_MetaMapReferenciaConfiguration() {

            this.ToTable("Tb_Cre_MetaMapReferencia");

            this.HasKey(c => new { c.Id, c.Referencia});


            this.Property(c => c.Referencia).IsRequired().HasMaxLength(256);
            this.Property(c => c.SucursalId_FK).IsOptional();
            this.Property(c => c.MetaMapVerification_Id).IsOptional().HasMaxLength(50);
            this.Property(c => c.MetaMapVerificationVideoAgreement_Id).IsOptional().HasMaxLength(50);


            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
