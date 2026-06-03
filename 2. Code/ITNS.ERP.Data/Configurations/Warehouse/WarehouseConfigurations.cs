
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class WarehouseConfigurations : EntityTypeConfiguration<Warehouse>
    {
        public WarehouseConfigurations()
        {
            this.ToTable("Tb_WHS_Warehouse");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                m.Cat_CompanyId_FK
                ,m.Code
                
            }).IsUnique();

            this.HasRequired(a => a.Company)
                .WithMany(a => a.Warehouse)
                .HasForeignKey(a => a.Cat_CompanyId_FK);

            this.HasRequired(a => a.TypeWarehouse)
                .WithMany(a => a.Warehouse)
                .HasForeignKey(a => a.Sys_TypeWarehouseId_FK);

            this.HasRequired(a => a.Account)
                .WithMany(a => a.Warehouse)
                .HasForeignKey(a => a.Cat_AccountId_FK);

            this.HasRequired(a => a.City)
                .WithMany(a => a.Warehouse)
                .HasForeignKey(a => a.Cat_CityId_FK);

            this.HasOptional(a => a.Provider)
                .WithMany(a => a.Warehouse)
                .HasForeignKey(a => a.Cat_ProviderId_FK);
             
            this.HasOptional(a => a.Region)
                .WithMany(a => a.Warehouse)
                .HasForeignKey(a => a.Cat_RegionId_FK);

            this.HasOptional(a => a.Customer)
                .WithMany(a => a.Warehouse)
                .HasForeignKey(a => a.Cat_CustomerId_Fk);

            this.HasOptional(a => a.PriceList)
                .WithMany(a => a.Warehouse)
                .HasForeignKey(a => a.Cat_PriceListId_FK);

            this.HasOptional(a => a.SpeecialOffer)
                .WithMany(a => a.Warehouse_offer)
                .HasForeignKey(a => a.Cat_PLSpeecialOfferId_FK);


            this.HasOptional(a => a.AccountSale)
                .WithMany(a => a.WarehouseSale)
                .HasForeignKey(a => a.Cat_AccountSaleId_FK);

            this.HasOptional(a => a.AccountCustomer)
                .WithMany(a => a.WarehouseCustomer)
                .HasForeignKey(a => a.Cat_AccountCustomerId_FK);

            #region Branch
            this.HasOptional(a => a.Zone)
                .WithMany(a => a.Warehouse)
                .HasForeignKey(a => a.Cat_ZoneId_FK);

            this.HasOptional(a => a.Division)
                .WithMany(a => a.Warehouse)
                .HasForeignKey(a => a.Cat_DivisionId_FK);

            this.HasOptional(a => a.Plaza)
                .WithMany(a => a.Warehouse)
                .HasForeignKey(a => a.Cat_PlazaId_FK);

            this.HasOptional(a => a.BranchClassification)
                .WithMany(a => a.Warehouse)
                .HasForeignKey(a => a.Cat_BranchClassificationId_FK);

            this.HasOptional(a => a.BranchType)
                .WithMany(a => a.Warehouse)
                .HasForeignKey(a => a.Cat_BranchTypeId_FK);


            this.HasOptional(a => a.ValueTaxes)
                .WithMany(a => a.Warehouse)
                .HasForeignKey(a => a.ValueTaxesId_Fk);


            this.HasOptional(a => a.Cre_Socio)
                .WithMany(a => a.Warehouse)
                .HasForeignKey(a => a.Cre_SocioId_FK);

            this.HasOptional(a => a.Cre_Convenio)
                .WithMany(a => a.Warehouse)
                .HasForeignKey(a => a.Cat_Cre_ConvenioId_FK);

            this.Property(u => u.SecondFiscalAddress).IsRequired();

            this.HasOptional(a => a.FiscalAddress)
               .WithMany(a => a.Warehouse)
               .HasForeignKey(a => a.Cat_FiscalAddressId_Fk);

            this.HasOptional(a => a.CreTemplateCredito)
                .WithMany(a => a.Warehouse)
                .HasForeignKey(a => a.Cre_TemplateCredito_FK);

            this.Property(c => c.Limit_TAE).IsOptional();
           

            #endregion


            this.Property(u => u.Code).IsRequired().HasMaxLength(20);
            this.Property(u => u.Name).IsRequired().HasMaxLength(120);
            this.Property(u => u.InitialReceipt).IsRequired();
            this.Property(u => u.InitialLot).IsRequired();
            this.Property(u => u.Active).IsRequired();

            this.Property(c => c.Street).IsRequired().HasMaxLength(120);
            this.Property(c => c.OutdoorNumber).IsRequired().HasMaxLength(10);
            this.Property(c => c.InteriorNumber).IsOptional().HasMaxLength(10);
            this.Property(c => c.ReferenceStreet).IsOptional().HasMaxLength(300);
            this.Property(c => c.Colony).IsRequired().HasMaxLength(120);
            this.Property(c => c.PostalCode).IsRequired();
            this.Property(c => c.Logistic).IsOptional();
            this.Property(c => c.Inspection).IsRequired();
            this.Property(c => c.PhoneNumber).IsOptional().HasMaxLength(300);
            this.Property(c => c.Expense).IsOptional().HasPrecision(18, 6);
            this.Property(c => c.QualityCertificate).IsRequired();
            this.Property(c => c.OriginCertificate).IsRequired();
            this.Property(c => c.IsABreathalyzer).IsRequired();
            this.Property(c => c.Payment).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.NoEDR).IsRequired();


            this.Property(c => c.LimitCash).IsRequired();
            this.Property(c => c.LimitEqCredential).IsRequired();

            this.Property(c => c.POS_NextFolio).IsOptional();
            this.Property(c => c.TimeZoneId).IsOptional();

            this.Property(c => c.Longitud).IsOptional();
            this.Property(c => c.Latitud).IsOptional();
            this.Property(c => c.SalesWithin_Soriana).IsRequired();
            this.Property(c => c.SorianaID).IsOptional().HasMaxLength(10);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}