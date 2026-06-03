using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
  public   class Logistic_DestinyConfigurations : EntityTypeConfiguration<Logistic_Destiny>
    {
        public Logistic_DestinyConfigurations()
        {
            this.ToTable("Tb_LO_Destiny");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Logistic)
              .WithMany(a => a.Logistic_Destiny)
              .HasForeignKey(a => a.Log_LogisticId_FK);

            this.HasOptional(a => a.Warehouse)
              .WithMany(a => a.Logistic_Destiny)
              .HasForeignKey(a => a.WHS_WarehouseId_FK);

            this.HasOptional(a => a.DES_City)
              .WithMany(a => a.Logistic_Destiny)
              .HasForeignKey(a => a.DES_CityId_FK);
             

            this.Property(c => c.DES_Street).IsOptional().HasMaxLength(120);
            this.Property(c => c.DES_OutdoorNumber).IsOptional().HasMaxLength(10);
            this.Property(c => c.DES_InteriorNumber).IsOptional().HasMaxLength(10);
            this.Property(c => c.DES_ReferenceStreet).IsOptional().HasMaxLength(300);
            this.Property(c => c.DES_Colony).IsOptional().HasMaxLength(120);
            this.Property(c => c.DES_PostalCode).IsOptional().HasMaxLength(10);

            this.Property(c => c.IsWarehouse).IsOptional(); 

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}