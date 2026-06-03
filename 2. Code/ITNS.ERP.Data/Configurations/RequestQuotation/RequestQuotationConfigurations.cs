using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class RequestQuotationConfigurations : EntityTypeConfiguration<RequestQuotation>
    {
        public RequestQuotationConfigurations()
        {
            this.ToTable("Tb_RQ_RequestQuotation");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                m.Cat_CompanyId_FK
                ,m.Folio
            });

            this.HasRequired(c => c.Company)
                .WithMany(c => c.RequestQuotation)
                .HasForeignKey(c => c.Cat_CompanyId_FK);

            this.HasRequired(c => c.Customer)
                .WithMany(c => c.RequestQuotation)
                .HasForeignKey(c => c.Cat_CustumerId_FK);

            this.HasRequired(c => c.RequestQuotationStatus)
                .WithMany(c => c.RequestQuotation)
                .HasForeignKey(c => c.Sys_RequestQuotationStatusId_FK);

            this.HasRequired(c => c.User)
                .WithMany(c => c.RequestQuotation)
                .HasForeignKey(c => c.Created_User);

            //this.HasRequired(c => c.UserDetail)
            //    .WithMany(c => c.RequestQuotation)
            //    .HasForeignKey(c => c.UserID_FK);

            //this.HasRequired(c => c.Customer)
            //    .WithMany(c => c.RequestQuotation)
            //    .HasForeignKey(c => c.CustumerID_FK);

            this.HasOptional(c => c.RequestQuotationMaterialData)
                .WithRequired(c => c.RequestQuotation);

            this.HasOptional(c => c.RequestQuotationPurchase)
                .WithRequired(c => c.RequestQuotation);

            this.HasOptional(c => c.RequestQuotationEngineer)
                .WithRequired(c => c.RequestQuotation);

            this.HasOptional(c => c.RequestQuotationProcess)
               .WithRequired(c => c.RequestQuotation);

            this.HasOptional(c => c.RequestQuotationProduction)
                .WithRequired(c => c.RequestQuotation);

            this.HasOptional(c => c.RequestQuotationPlanning)
                .WithRequired(c => c.RequestQuotation);

            this.HasOptional(c => c.RequestQuotationQuoter)
                .WithRequired(c => c.RequestQuotation);

            //this.HasRequired(c => c.RequestQuotationStatus)
            //    .WithMany(c => c.RequestQuotation)
            //    .HasForeignKey(c => c.StatusID_FK);  


            this.HasOptional(c => c.RequestQuotation_Parent)
                .WithMany(c => c.RequestQuotation_Children)
                .HasForeignKey(c => c.ParentId_Fk);


            this.Property(m => m.Folio).IsRequired();
            this.Property(m => m.ProyectName).IsRequired().HasMaxLength(120);
            this.Property(m => m.ProductName).IsRequired().HasMaxLength(120);
            this.Property(m => m.PartCustomer).IsRequired().HasMaxLength(120); 
            this.Property(m => m.Contact).IsRequired().HasMaxLength(120);
            this.Property(m => m.DateApplication).IsRequired();
            this.Property(m => m.SalePrice).IsOptional().HasPrecision(18, 6);
            this.Property(m => m.Product).IsOptional().HasMaxLength(20);
            this.Property(m => m.Old).IsRequired();

            this.Property(m => m.Version).IsOptional();

            this.Property(m => m.Created_User).IsRequired();
            this.Property(m => m.Created_Date).IsRequired();
            this.Property(m => m.Modified_User).IsOptional();
            this.Property(m => m.Modified_Date).IsOptional();
        }
    }
}

