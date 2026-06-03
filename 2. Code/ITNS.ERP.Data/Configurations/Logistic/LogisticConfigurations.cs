using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class LogisticConfigurations : EntityTypeConfiguration<Logistic>
    {
        public LogisticConfigurations()
        {
            this.ToTable("Tb_LO_Logistic");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Logistic_Status)
              .WithMany(a => a.Logistic)
              .HasForeignKey(a => a.Sys_StatusId_FK);

            this.HasRequired(a => a.PurchaseOrder)
              .WithMany(a => a.Logistic)
              .HasForeignKey(a => a.PO_PurchaseOrderId_FK);

            this.HasOptional(a => a.CargoShip_D)
              .WithMany(a => a.Logistic_D)
              .HasForeignKey(a => a.Cat_CargoShip_DId_FK);

            this.HasOptional(a => a.CargoShip_C)
              .WithMany(a => a.Logistic_C)
              .HasForeignKey(a => a.Cat_CargoShip_CId_FK);

            this.HasOptional(a => a.Naviera)
              .WithMany(a => a.Logistic)
              .HasForeignKey(a => a.Cat_NavieraId_FK);

            this.HasRequired(a => a.TypeLogistic)
              .WithMany(a => a.Logistic)
              .HasForeignKey(a => a.Cat_TypeLogisticId_FK);

            this.HasOptional(a => a.Provider)
              .WithMany(a => a.Logistic)
              .HasForeignKey(a => a.Cat_ProviderId_FK);

            this.HasOptional(a => a.UserManager)
              .WithMany(a => a.Logistic)
              .HasForeignKey(a => a.UserManager_Id_FK);

            this.HasOptional(a => a.Buyers)
              .WithMany(a => a.Logistic)
              .HasForeignKey(a => a.Cat_BuyerId_FK);
             
            this.HasOptional(a => a.OR_City)
              .WithMany(a => a.ORLogistic)
              .HasForeignKey(a => a.OR_CityId_FK);

            this.HasOptional(a => a.WarehouseOR)
              .WithMany(a => a.LogisticOR)
              .HasForeignKey(a => a.OR_WarehouseId_FK);

            this.Property(u => u.Container).IsOptional().HasMaxLength(50);
            this.Property(u => u.BL).IsOptional().HasMaxLength(50);
            this.Property(u => u.Booking).IsOptional().HasMaxLength(50);
            this.Property(u => u.seal_numbers).IsOptional().HasMaxLength(50);
            this.Property(u => u.Comments).IsOptional();

            this.Property(u => u.Week).IsRequired();
            this.Property(u => u.ETD_WS).IsOptional();
            this.Property(u => u.ETD).IsOptional();

            this.Property(u => u.ETAWeek).IsRequired();
            this.Property(u => u.ETA_WS).IsOptional();
            this.Property(u => u.ETA).IsOptional();

            this.Property(u => u.ATD).IsOptional();
            this.Property(u => u.ATA).IsOptional();

            this.Property(u => u.National_Terr).IsOptional();
            this.Property(u => u.Destiny).IsOptional();
            this.Property(u => u.Cost).IsOptional();
            this.Property(u => u.Date_Delivery).IsOptional();
            this.Property(u => u.Date_DeliveryReal).IsOptional();

            this.Property(c => c.OR_Street).IsOptional().HasMaxLength(120);
            this.Property(c => c.OR_OutdoorNumber).IsOptional().HasMaxLength(10);
            this.Property(c => c.OR_InteriorNumber).IsOptional().HasMaxLength(10);
            this.Property(c => c.OR_ReferenceStreet).IsOptional().HasMaxLength(300);
            this.Property(c => c.OR_Colony).IsOptional().HasMaxLength(120);
            this.Property(c => c.OR_PostalCode).IsOptional().HasMaxLength(10);

            this.Property(c => c.UM_SAT).IsOptional().HasMaxLength(300);
            this.Property(c => c.Qyt_Box).IsOptional().HasPrecision(18, 6);
            this.Property(c => c.DistancyKM).IsOptional().HasPrecision(18, 6);
            this.Property(c => c.Custody).IsOptional().HasPrecision(18, 6);

            this.Property(c => c.ProblemIMP).IsOptional();
            this.Property(c => c.CommentProblemIMP).IsOptional().HasMaxLength(1000);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}