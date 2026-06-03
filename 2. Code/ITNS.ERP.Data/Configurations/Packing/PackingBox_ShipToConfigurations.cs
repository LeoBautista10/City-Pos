
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    class PackingBox_ShipToConfigurations : EntityTypeConfiguration<PackingBox_ShipTo>
    {
        public PackingBox_ShipToConfigurations()
        {
            this.ToTable("Tb_PB_PackingBox_ShipTo");
            this.HasKey<int>(m => m.Id);

            this.HasRequired(c => c.PackingBox)
                .WithMany(c => c.PackingBox_ShipTo)
                .HasForeignKey(c => c.PB_PackingBoxId_FK);

            this.HasOptional(m => m.City)
                .WithMany(m => m.PackingBox_ShipTo)
                .HasForeignKey(m => m.Cat_CityId_FK);


            this.Property(c => c.Txt_Country).IsOptional().HasMaxLength(120);
            this.Property(c => c.Txt_State).IsOptional().HasMaxLength(120);
            this.Property(c => c.Txt_City).IsOptional().HasMaxLength(120);

            this.Property(c => c.Name).IsRequired().HasMaxLength(120);
            this.Property(c => c.Street).IsRequired().HasMaxLength(120);
            this.Property(c => c.OutdoorNumber).IsOptional().HasMaxLength(120);
            this.Property(c => c.InteriorNumber).IsOptional().HasMaxLength(15);
            this.Property(c => c.ReferenceStreet).IsOptional();//.HasMaxLength(300);
            this.Property(c => c.Colony).IsRequired().HasMaxLength(120);
            this.Property(c => c.PostalCode).IsRequired().HasMaxLength(10);
            this.Property(c => c.PhoneNumber).IsOptional().HasMaxLength(120); 

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
