using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class PurchaseOrderExternalConfigurations : EntityTypeConfiguration<PurchaseOrderExternal>
    {
        public PurchaseOrderExternalConfigurations()
        {

            this.ToTable("Tb_PO_PurchaseOrderExternal");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                m.Cat_CompanyId_FK
                ,
                m.Folio
            });

            this.HasRequired(a => a.Company)
                .WithMany(a => a.PurchaseOrderExternals)
                .HasForeignKey(a => a.Cat_CompanyId_FK);

            this.HasRequired(a => a.User)
                .WithMany(a => a.PurchaseOrderExternal)
                .HasForeignKey(a => a.Created_User);

            this.HasOptional(a => a.ExchangeCoverage)
                .WithMany(a => a.PurchaseOrderExternal)
                .HasForeignKey(a => a.ExchangeCoverageId_FK);

            this.HasOptional(a => a.PurchaseStatus)
            .WithMany(a => a.PurchaseOrderExternal)
            .HasForeignKey(a => a.Sys_StatusId_FK);


            this.Property(u => u.Folio).IsRequired();
            this.Property(u => u.FolioOriginal).IsRequired().HasMaxLength(15);

            this.Property(u => u.ContractDate).IsRequired();
            this.Property(u => u.BookingsTrafficDepartment).IsRequired();
            this.Property(U => U.PurchasescPrintSymb).IsRequired();
            this.Property(U => U.PurchaseIncotermCode).IsRequired();
            this.Property(U => U.DealCardLine).IsRequired();
            this.Property(U => U.CasesLoaded).IsRequired();
            this.Property(U => U.NetWeightLoaded).IsRequired();
            this.Property(U => U.NetWeightLoadedUnit).IsRequired();
            this.Property(U => U.PurchasePrice).IsRequired();
            this.Property(U => U.PurchasePriceUnit).IsRequired();
            this.Property(U => U.PurchaseQuantity).IsRequired();
            this.Property(U => U.PurchaseQuantityUnit).IsRequired();
            this.Property(u => u.Used).IsRequired();
            this.Property(u => u.Active).IsRequired();
            this.Property(u => u.INC_PO).IsRequired();

            this.Property(u => u.IsAuthorizedToClose).IsRequired();
            this.Property(u => u.UserId_AuthorizedToClose).IsOptional();
            this.Property(u => u.Date_AuthorizedToClose).IsOptional();
            this.Property(u => u.CommentsReject_ClosePO).IsOptional().HasMaxLength(300);
            this.Property(u => u.UserReject_ClosePO).IsOptional();
            this.Property(u => u.DateReject_ClosePO).IsOptional();

            this.Property(a => a.Created_Date).IsRequired();
            this.Property(a => a.Modified_User).IsOptional();
            this.Property(a => a.Modified_Date).IsOptional();



        }
    }
}
