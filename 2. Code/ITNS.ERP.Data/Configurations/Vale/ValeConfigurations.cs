using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class ValeConfigurations : EntityTypeConfiguration<Vales>
    {
        public ValeConfigurations()
        {
            this.ToTable("Tb_Val_Vales");
            this.HasKey(m => m.Id);


            this.HasRequired(a => a.Company)
                .WithMany(a => a.Vales)
                .HasForeignKey(a => a.Cat_CompanyId_FK);

            this.HasRequired(a => a.UserCreate)
                .WithMany(a => a.ValesCreate)
                .HasForeignKey(a => a.Created_User);

            this.HasOptional(a => a.Provider)
              .WithMany(a => a.Vales)
              .HasForeignKey(a => a.Cat_ProviderId_FK);
             

            this.HasOptional(m => m.PurchaseOrder)
                .WithMany(m => m.Vales)
                .HasForeignKey(m => m.PO_PurchaseOrderId_FK);


            this.HasOptional(m => m.PickingList)
                .WithMany(m => m.Vales)
                .HasForeignKey(m => m.PIC_PickingListId_FK);

            this.HasOptional(m => m.UserAuthorization)
                .WithMany(m => m.ValesAuthorization)
                .HasForeignKey(m => m.UserAuthorizationId_Fk);

            this.Property(u => u.Status).IsRequired();
            this.Property(u => u.ApplyTo).IsRequired();

            this.Property(u => u.Ammount).IsOptional().HasPrecision(18, 6); 
            this.Property(u => u.Folio).IsRequired();
            this.Property(a => a.Comments).HasMaxLength(300).IsOptional();

            this.Property(a => a.CommentsAuthoprization).HasMaxLength(600).IsOptional();
     


            this.HasOptional(m => m.ClassificationVale)
                .WithMany(m => m.Vales)
                .HasForeignKey(m => m.Cat_ClassificationValeId_Fk);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}