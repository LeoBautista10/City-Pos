using ITNS.ERP.Model;

using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_MetaMapTransaccionesConfiguration : EntityTypeConfiguration<Cre_MetaMapTransacciones>
    {
        public Cre_MetaMapTransaccionesConfiguration()
        {

            this.ToTable("Tb_Cre_MetaMapTransacciones");

            this.HasKey(c => c.Id);


            this.Property(c => c.Fecha).IsRequired();
            this.Property(c => c.Info).IsRequired();
            this.Property(c => c.MetaMapReferenciaId_FK).IsOptional();
            this.Property(c => c.SucursalId_FK).IsOptional();


            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
