using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class CFDI_InvoiceTransferInformation_GoodsConfigurations : EntityTypeConfiguration<CFDI_InvoiceTransferInformation_Goods>
    {
        public CFDI_InvoiceTransferInformation_GoodsConfigurations()
        {
            this.ToTable("Tb_CFDI_InvoiceTransferInformation_Goods");
            this.HasKey(m => m.Id);

            this.HasRequired(s => s.CFDI_InvoiceTransferInformation)
               .WithMany(c => c.CFDI_InvoiceTransferInformation_Goods)
               .HasForeignKey(s => s.CFDI_InvoiceTransferInformationId_FK);

            this.HasRequired(s => s.UnitOfMeasure)
                .WithMany(c => c.CFDI_InvoiceTransferInformation_Goods)
                .HasForeignKey(s => s.UnitOfMeasureId_FK);

            this.HasOptional(s => s.SAT_CPorte_TipoEmbalaje)
                .WithMany(c => c.CFDI_InvoiceTransferInformation_Goods)
                .HasForeignKey(s => s.TipoEmbalajeId_FK);

            this.HasOptional(s => s.Currency)
                .WithMany(c => c.CFDI_InvoiceTransferInformation_Goods)
                .HasForeignKey(s => s.CurrencyId_FK);

            this.HasOptional(s => s.SAT_CPorte_MaterialPeligroso)
                .WithMany(c => c.CFDI_InvoiceTransferInformation_Goods)
                .HasForeignKey(s => s.MaterialPeligrosoId_FK);

            this.HasOptional(s => s.SAT_CPorte_TipoMateria)
                .WithMany(c => c.CFDI_InvoiceTransferInformation_Goods)
                .HasForeignKey(s => s.Sys_SAT_CPorte_TipoMateriaId_FK);

            this.Property(c => c.BienesTransp).IsRequired().HasMaxLength(10);//clave producto/servicio (SAT)
            this.Property(c => c.ClaveSTCC).IsOptional().HasMaxLength(10);//para transporte ferroviario
            this.Property(c => c.Descripcion).IsRequired().HasMaxLength(1000);
            this.Property(c => c.Cantidad).IsRequired().HasPrecision(18, 4);
            this.Property(c => c.Dimensiones).IsOptional().HasMaxLength(120);
            this.Property(c => c.Peso_Kg).IsRequired().HasPrecision(18, 4);
            this.Property(c => c.MaterialPeligroso).IsRequired();
            //this.Property(c => c.CveMaterialPeligroso).IsOptional().HasMaxLength(12);//para transporte ferroviario
            this.Property(c => c.DescripEmbalaje).IsRequired().HasMaxLength(100);
            this.Property(c => c.ValorMercancia).IsOptional().HasPrecision(18, 6);

            this.Property(c => c.PesoBruto).IsOptional().HasPrecision(18, 4);
            this.Property(c => c.PesoNeto).IsOptional().HasPrecision(18, 4);
            this.Property(c => c.PesoTara).IsOptional().HasPrecision(18, 4);
            this.Property(c => c.NumPiezas).IsOptional();

            this.Property(c => c.FraccionArancelaria).IsOptional().HasMaxLength(15);
            this.Property(c => c.UUIDComercioExt).IsOptional().HasMaxLength(40);

            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Created_User).IsRequired();
            this.Property(a => a.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
