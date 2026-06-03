using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
   public class SA_POSConfigurations : EntityTypeConfiguration<SA_POS>
    {
        public SA_POSConfigurations()
        {
            this.ToTable("Tb_SA_POS");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                m.Cat_CompanyId_FK,
                m.Folio,
                m.ReferenceId
            });



            //this.HasIndex(m => new
            //{
            //    m.Cat_CompanyId_FK,
            //    m.Cat_BranchOfficeId_FK,
            //    m.Folio
            //}).IsUnique();


            this.HasRequired(a => a.Company)
                .WithMany(a => a.SA_POS)
                .HasForeignKey(a => a.Cat_CompanyId_FK);

            this.HasRequired(a => a.Warehouse)
                .WithMany(a => a.SA_POS)
                .HasForeignKey(a => a.Cat_BranchOfficeId_FK);

            this.HasRequired(a => a.Customer)
                .WithMany(a => a.SA_POS)
                .HasForeignKey(a => a.Cat_CustomerId_FK);

            this.HasRequired(a => a.RetailTypeSale)
                .WithMany(a => a.SA_POS)
                .HasForeignKey(a => a.RetailTypeSaleId_FK);

            this.HasRequired(a => a.UserCreated)
                .WithMany(a => a.SA_POS)
                .HasForeignKey(a => a.Created_User);

            this.HasOptional(a => a.Prospect)
                .WithMany(a => a.SA_POS_Prospect)
                .HasForeignKey(a => a.Cat_ProspectId_FK);

            this.HasOptional(m => m.SA_POSCreditPayJoy)
                .WithRequired(m => m.SA_POS);

            this.HasOptional(m => m.SA_POSMonthlyPayment)
                .WithRequired(m => m.SA_POS);

            this.HasOptional(m => m.SA_POSSwap)
                .WithRequired(m => m.SA_POS);


            this.HasOptional(m => m.POS_Origin)
                .WithMany(m => m.POS_Children)
                .HasForeignKey(m => m.SwapOriginPOSId_FK);

            this.HasOptional(a => a.RetailReasonForCancellation)
                 .WithMany(a => a.SA_POS)
                 .HasForeignKey(a => a.ReasonCancelationId_FK);

            this.HasOptional(m => m.SA_POSInvoice)
                .WithRequired(m => m.SA_POS);


            this.HasOptional(m => m.SA_POSLocation)
                .WithRequired(m => m.SA_POS);

            this.Property(c => c.Status).IsRequired();
            this.Property(c => c.ReturnStatus).IsOptional();
            this.Property(c => c.Folio).IsRequired().HasMaxLength(15);
            this.Property(c => c.RequireInvoice).IsRequired();
            this.Property(c => c.Invoiced).IsOptional();
            this.Property(c => c.ErrorInvoiced).IsOptional();
            this.Property(c => c.ErrorInvoiceDescription).IsOptional();

            this.Property(c => c.Subtotal).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.WithheldTax).IsOptional().HasPrecision(18, 6);
            this.Property(c => c.TransferTax).IsOptional().HasPrecision(18, 6);
            this.Property(c => c.Discount).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Total).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.TotalReturned).IsOptional().HasPrecision(18, 6);
            this.Property(c => c.PayBefore).IsOptional();
            this.Property(c => c.PendingPayment).IsOptional().HasPrecision(18, 6);
            this.Property(c => c.RequireInsurance).IsRequired();
            this.Property(c => c.Review).IsRequired();
            this.Property(c => c.CommentsReturned).HasMaxLength(250).IsOptional();
            this.Property(c => c.CommentsCancelation).HasMaxLength(250).IsOptional();
            this.Property(c => c.Comments).HasMaxLength(250).IsOptional();

            this.Property(c => c.ReferenceId).HasMaxLength(60).IsOptional();

            this.HasOptional(a => a.CKT_Prospectador)
                .WithMany(a => a.POSProspectador)
                .HasForeignKey(a => a.CKT_ProspectadorId_Fk);


            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
