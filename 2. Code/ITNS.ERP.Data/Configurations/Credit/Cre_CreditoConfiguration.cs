using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_CreditoConfiguration : EntityTypeConfiguration<CreCredito>
    {
        public Cre_CreditoConfiguration() {

            this.ToTable("Tb_Cre_Credito");

            this.HasKey(m => m.Id);

            this.HasRequired(s => s.Company)
            .WithMany(c => c.Creditos)
            .HasForeignKey(s => s.CompanyId_FK);

            this.HasRequired(s => s.Warehouse)
            .WithMany(c => c.Creditos)
            .HasForeignKey(s => s.WarehouseId_FK);

            this.HasRequired(s => s.Cliente)
            .WithMany(c => c.Creditos)
            .HasForeignKey(s => s.ClienteId_FK);

            this.HasRequired(s => s.Vendedor)
            .WithMany(c => c.Creditos)
            .HasForeignKey(s => s.VendedorId_FK);

            this.HasRequired(s => s.Producto)
            .WithMany(c => c.Creditos)
            .HasForeignKey(s => s.ProductoId_FK);

            this.HasOptional(s => s.CirculoCredito)
            .WithMany(x => x.Credito)
            .HasForeignKey(s => s.CirculoCreditoId_FK);

            this.HasOptional(s => s.SA_POS)
            .WithMany(c => c.Credito)
            .HasForeignKey(s => s.SA_POSId_FK);

            this.HasOptional(m => m.RetailTypeSale)
               .WithMany(m => m.Creditos)
               .HasForeignKey(m => m.RetailTypeSaleId_FK);



            this.Property(c => c.NombreProducto).IsRequired().HasMaxLength(100);
            this.Property(c => c.DescripcionProducto).IsRequired().HasMaxLength(500);
            this.Property(c => c.MontoMaximoCredito).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.CalifBuroCredito).IsRequired();
            this.Property(c => c.InteresOrdinarioAnual).IsRequired().HasPrecision(18, 6);

            this.Property(c => c.DiasFraude).IsRequired();
            this.Property(c => c.DiasGracia).IsRequired();

            this.Property(c => c.SemanasPlazo).IsRequired();
            this.Property(c => c.Tipo).IsRequired();
            this.Property(c => c.ReactivacionLinea).IsRequired().HasPrecision(18, 6);

            this.Property(c => c.TotalCredito).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.TotalCapital).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.TotalIntereses).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.CapitalPagado).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.InteresPagado).IsRequired().HasPrecision(18, 6);

            this.Property(c => c.PathFotoEntrega).IsRequired().HasMaxLength(500);

            this.Property(c => c.MinCalifMin).IsOptional();
            this.Property(c => c.MinCalifMax).IsOptional();
            this.Property(c => c.MinCreditoMax).IsOptional();
            this.Property(c => c.MedCalifMin).IsOptional();
            this.Property(c => c.MedCalifMin).IsOptional();
            this.Property(c => c.MedCreditoMax).IsOptional();
            this.Property(c => c.AltoCalifMin).IsOptional();
            this.Property(c => c.AltoCalifMin).IsOptional();
            this.Property(c => c.AltoCreditoMax).IsOptional();

            this.Property(c => c.stpClabe).IsOptional().HasMaxLength(20);
            this.Property(c => c.MontoPreAutorizado).IsOptional();
            this.Property(c => c.FehaVigenciaPre).IsOptional();

            this.Property(c => c.SMSCode).IsOptional().HasMaxLength(10);
            this.Property(c => c.VigenciaCodigoSMS).IsOptional();

            this.Property(c => c.MontoPagoInicial).IsOptional();
            this.Property(c => c.MontoPagoEnganche).IsOptional();
            this.Property(c => c.MontoPagoComisiones).IsOptional();
            this.Property(c => c.MontoPagoDiferencial).IsOptional();
            this.Property(c => c.PagoAdicional).IsOptional();

            this.Property(c => c.FechaActivacionCredito).IsOptional();

            this.Property(c => c.CalifiCirculoCredito).IsOptional();
            this.Property(c => c.CalifBuro).IsOptional();

            this.Property(c => c.PrecioOriginalEquipo).IsOptional();

            this.Property(c => c.ClubPagoReferencia).IsOptional().HasMaxLength(50);

            this.Property(c => c.MontoPagoAutorizado).IsOptional();
            this.Property(c => c.VigenciaMontoPagoAutorizado).IsOptional();

            this.Property(c => c.OrigenCredito).IsOptional();


            this.Property(c => c.ConvenioId).IsOptional();
            this.Property(c => c.ConvenioNombre).IsOptional().HasMaxLength(255);
            this.Property(c => c.SocioId).IsOptional();
            this.Property(c => c.SocioNombre).IsOptional().HasMaxLength(255);


            this.Property(c => c.NumCambiosFechaPago).IsOptional();

            this.Property(c => c.TemplateCreditoId_FK).IsOptional();

            this.Property(c => c.Calificacion).IsOptional();

            this.Property(c => c.TipoScoring).IsOptional();

            this.Property(c => c.Activo).IsRequired();



            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();


        }
    }
}
