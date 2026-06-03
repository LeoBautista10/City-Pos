using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class AssetsConfigurations : EntityTypeConfiguration<Assets>
    {
        public AssetsConfigurations()
        {
            this.ToTable("Tb_Assets");
            this.HasKey(m => m.Id); 

            this.HasRequired(a => a.Company)
                .WithMany(a => a.Assets)
                .HasForeignKey(a => a.Cat_CompanyId_FK);

            this.HasRequired(a => a.Department)
                .WithMany(a => a.Assets)
                .HasForeignKey(a => a.Cat_DepartmentId_FK);

            this.HasRequired(a => a.Location)
                .WithMany(a => a.Assets)
                .HasForeignKey(a => a.Cat_LocationId_FK);

            this.HasRequired(a => a.AssetClassification)
                .WithMany(a => a.Assets)
                .HasForeignKey(a => a.Cat_AssetClassificationId_FK);

            this.HasRequired(a => a.UserManager)
                .WithMany(a => a.Assets)
                .HasForeignKey(a => a.AssetsManagerId_FK);

            this.HasRequired(a => a.Account)
                .WithMany(a => a.Assets)
                .HasForeignKey(a => a.Cat_AccountId_FK);

            this.HasOptional(a => a.ReceptionItem)
                .WithMany(a => a.Assets)
                .HasForeignKey(a => a.Re_ReceptionItemId_FK);

            this.HasRequired(a => a.Article)
                .WithMany(a => a.Assets)
                .HasForeignKey(a => a.Cat_ArticleId_FK);

            this.HasRequired(a => a.AssetsStatus)
                .WithMany(a => a.Assets)
                .HasForeignKey(a => a.Sys_AssetsStatusId_FK);

            this.HasRequired(a => a.Currency)
                .WithMany(a => a.Assets)
                .HasForeignKey(a => a.Cat_CurrencyId_FK);

            this.HasRequired(a => a.Provider)
                .WithMany(a => a.Assets)
                .HasForeignKey(a => a.Cat_ProviderId_FK);

            this.Property(u => u.Folio).IsRequired();
            this.Property(u => u.Name).IsRequired().HasMaxLength(300);
            this.Property(u => u.LabelNumber).IsRequired().HasMaxLength(120);
            this.Property(u => u.SerieNumber).IsRequired().HasMaxLength(120);
            this.Property(u => u.EconomicNumber).IsRequired().HasMaxLength(120);
            this.Property(u => u.Comment).IsRequired();


            this.Property(u => u.PurchaseOrder).IsRequired().HasMaxLength(120);
            this.Property(u => u.Invoice).IsRequired().HasMaxLength(120); 
            this.Property(u => u.OriginalValue).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.DateAdquire).IsRequired();
            this.Property(u => u.Warehouse_LotItem_Folio).IsOptional();


            this.Property(u => u.LeavingDate).IsRequired();
            this.Property(u => u.StartDepreciationDate).IsRequired();
            this.Property(u => u.BookValue).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.DevaluationComulative).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.MonthUser).IsRequired();
            this.Property(u => u.DepreciationMethod).IsRequired().HasMaxLength(120);
            this.Property(u => u.ExtraField1).IsOptional();
            this.Property(u => u.ExtraField2).IsOptional();
            this.Property(u => u.ExtraField3).IsOptional();
            this.Property(u => u.ExtraField4).IsOptional();
            this.Property(u => u.ExtraField5).IsOptional();
            this.Property(u => u.ExtraField6).IsOptional();
            #region Baja
            this.Property(u => u.Invoice_Folio).IsOptional();
            this.Property(u => u.Deregister_Comment).IsOptional();
            this.Property(u => u.Deregister_Status).IsOptional();
            this.Property(u => u.Deregister_UserAutoriceId_FK).IsOptional();
            this.Property(u => u.Deregister_Autorice_Date).IsOptional();

            //this.Property(u => u.TypeDeregister).IsOptional();



            this.HasOptional(a => a.TypeOfAssetDisposal)
            .WithMany(a => a.Assets)
            .HasForeignKey(a => a.TypeDeregister);



            #endregion

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
