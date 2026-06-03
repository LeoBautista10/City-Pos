using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class SA_POSLessPagoBalanceItemsConfigurations: EntityTypeConfiguration<SA_POSLessPagoBalanceItems>
    {
        public SA_POSLessPagoBalanceItemsConfigurations()
        {
            this.ToTable("Tb_SA_POS_LessPagoBalanceItems");
            this.HasKey(m => m.Id);


            this.HasRequired(a => a.SA_POSLessPagoBalance)
              .WithMany(a => a.SA_POSLessPagoBalanceItems)
              .HasForeignKey(a => a.SA_POSLessPagoBalanceId_FK);


            this.HasOptional(a => a.SA_POS)
                  .WithMany(a => a.SA_POSLessPagoBalanceItems)
                  .HasForeignKey(a => a.SA_POSId_FK);


            this.HasOptional(a => a.SA_POSItems)
                  .WithMany(a => a.SA_POSLessPagoBalanceItems)
                  .HasForeignKey(a => a.SA_POSItemId_FK);

            this.HasOptional(a => a.Article)
                  .WithMany(a => a.SA_POSLessPagoBalanceItems)
                  .HasForeignKey(a => a.Cat_ItemId_FK);

            this.HasOptional(a => a.Warehouse)
                 .WithMany(a => a.SA_POSLessPagoBalanceItems)
                 .HasForeignKey(a => a.WHS_BranchOfficeId_FK);



            this.HasOptional(a => a.DeviceFound_Warehouse)
                 .WithMany(a => a.SA_POSLessPagoBalanceItems_DeviceFound)
                 .HasForeignKey(a => a.DeviceFoundIn_WHS_BranchId_FK);

            this.Property(u => u.IdMiembro).HasMaxLength(20);
            this.Property(u => u.NombreDelCliente).HasMaxLength(120);
            this.Property(u => u.NumeroDePedido).HasMaxLength(20);
            this.Property(u => u.NumeroDeTelefonoAntiguo).HasMaxLength(13);
            this.Property(u => u.NumeroDeTelefonoActual).HasMaxLength(13);
            this.Property(u => u.IdDispositivo).HasMaxLength(10);
            this.Property(u => u.ModeloDeCelular).HasMaxLength(60);
            this.Property(u => u.PrecioConIva).IsRequired().HasPrecision(18, 2);
            this.Property(u => u.PagoInicial).IsRequired().HasPrecision(18, 2);
            this.Property(u => u.MontoFinanciado).IsRequired().HasPrecision(18, 2);
            this.Property(u => u.PlazosPagados).IsRequired();
            this.Property(u => u.MontoPagado).IsRequired().HasPrecision(18, 2);
            this.Property(u => u.Remanente).IsRequired().HasPrecision(18, 2);
            this.Property(u => u.MontoTotalDeLaDeuda).IsRequired().HasPrecision(18, 2);
            this.Property(u => u.PrecioConIva).IsRequired().HasPrecision(18, 2);
            this.Property(u => u.PlanDePagos).IsRequired();
            this.Property(u => u.EstaVencido).IsOptional();
            this.Property(u => u.MetodoDeFinanciamiento).IsRequired().HasMaxLength(60);
            this.Property(u => u.FechaDeCompra).IsRequired();
            this.Property(u => u.Imei).IsOptional().HasMaxLength(20);
            this.Property(u => u.Tienda).IsOptional().HasMaxLength(60);
            this.Property(u => u.Vendedor).IsOptional().HasMaxLength(60);


            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();

        }
    }
}
