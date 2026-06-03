
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class CustomerShipToConfigurations : EntityTypeConfiguration<CustomerShipTo>
    {
        public CustomerShipToConfigurations()
        {
            this.ToTable("Tb_Cat_CustomerShipTo");
            this.HasKey(m => m.Id);
            

            this.HasRequired(m => m.Customer)
                .WithMany(m => m.CustomerShipTo)
                .HasForeignKey(m => m.Cat_CustomerId_FK);

            this.HasOptional(m => m.City)
                .WithMany(m => m.CustomerShipTo)
                .HasForeignKey(m => m.Cat_CityId_FK);

            this.HasOptional(m => m.CustomsRegime)
            .WithMany(m => m.CustomerShipTo)
            .HasForeignKey(m => m.TypeOperationId);

            this.HasOptional(m => m.LegendInvoice)
                 .WithMany(m => m.CustomerShipTo)
                 .HasForeignKey(m => m.Cat_LegentInvoiceId_FK);

            this.HasOptional(m => m.ExternalConnection)
                .WithMany(m => m.CustomerShipTo)
                .HasForeignKey(m => m.SellerCenterId_FK);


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
            this.Property(c => c.Active).IsRequired();

            this.Property(c => c.TAxId).IsOptional().HasMaxLength(120);
            this.Property(c => c.CodeImmex).IsOptional().HasMaxLength(120);
            
            
            this.Property(a=>a.CustomerEmailId).IsOptional();//from seller center
            this.Property(a => a.F_SC_City).IsOptional().HasMaxLength(50);
            this.Property(a => a.F_SC_State).IsOptional().HasMaxLength(50);

            this.Property(a => a.PlaceShipto).IsOptional();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}