using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class PickingListConfigurations : EntityTypeConfiguration<PickingList>
    {
        public PickingListConfigurations()
        {
            this.ToTable("Tb_PiL_PickingList");
            this.HasKey(m => m.Id);

            this.HasRequired(s => s.User)
                .WithMany(c => c.PickingList)
                .HasForeignKey(c => c.Created_User);

            this.HasRequired(s => s.Sale)
                 .WithMany(c => c.PickingList)
                 .HasForeignKey(c => c.SA_SaleId_FK);

            this.HasRequired(s => s.Sale_Status)
                 .WithMany(c => c.PickingList)
                 .HasForeignKey(c => c.SA_StatusId_FK);

            this.HasOptional(m => m.ValueTaxes)
                .WithMany(m => m.PickingList)
                .HasForeignKey(m => m.Cat_ValueTaxesId_FK);

            this.HasOptional(m => m.Transit)
                .WithMany(m => m.PickingList)
                .HasForeignKey(m => m.Cat_TransitId_FK);


           
            this.Property(c => c.Folio).IsRequired();
            this.Property(c => c.Invoiced).IsOptional();
            this.Property(c => c.Observations).IsOptional().HasMaxLength(1000);
            this.Property(c => c.ObservationAarehouse).IsOptional().HasMaxLength(300);
            this.Property(c => c.ObservationsCancel).IsOptional().HasMaxLength(300);
            this.Property(c => c.CodeAuthorizationProject).IsOptional().HasMaxLength(15);
            this.Property(c => c.ProjectSale_InternalObservations).IsOptional().HasMaxLength(1000);
            this.Property(c => c.ProjectSale_Terms).IsOptional().HasMaxLength(1000);

            this.Property(c => c.RetentionRate).IsOptional().HasPrecision(18, 4);
            this.Property(c => c.RetentionAmount).IsOptional().HasPrecision(18, 6);

            this.Property(c => c.ExitInventoryManual).IsOptional();
            this.Property(c => c.AutomaticInvoiced).IsRequired();
            this.Property(c => c.ReservedItems).IsRequired();
            this.Property(c => c.ItsADraft).IsRequired();

            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
