using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class ReceptionConfigurations : EntityTypeConfiguration<Reception>
    {
        public ReceptionConfigurations()
        {
            this.ToTable("Tb_RE_Reception");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                m.Cat_CompanyId_FK
                ,m.Folio
            });

            this.HasRequired(a => a.Company)
                .WithMany(a => a.Reception)
                .HasForeignKey(a => a.Cat_CompanyId_FK);

            this.HasRequired(a => a.PurchaseOrder)
                .WithMany(a => a.Reception)
                .HasForeignKey(a => a.PO_PurchaseOrderId_FK);

            this.HasRequired(a => a.User)
                .WithMany(a => a.Reception)
                .HasForeignKey(a => a.Created_User);

            this.HasOptional(a => a.PPInvoice)
            .WithMany(a => a.Receptions)
            .HasForeignKey(a => a.PPInvoice_PedimentoId_FK);

            
            this.Property(u => u.Folio).IsRequired();
            this.Property(u => u.ExchangeRate).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.Pedimento).IsOptional().HasMaxLength(16);
            this.Property(u => u.Closed).IsRequired();
            this.Property(u => u.Cancel).IsRequired();
            this.Property(u => u.Comments).IsOptional().HasMaxLength(350);
            this.Property(u => u.Draft).IsRequired();


            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}