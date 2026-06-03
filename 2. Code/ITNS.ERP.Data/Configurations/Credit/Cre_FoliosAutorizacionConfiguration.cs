using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_FoliosAutorizacionConfiguration : EntityTypeConfiguration<CreFoliosAutorizacion>
    {
        public Cre_FoliosAutorizacionConfiguration() {

            this.ToTable("Tb_Cre_FoliosAutorizacion");

            this.HasKey(m => m.Id);

            this.HasRequired(s => s.Solicitante)
            .WithMany(c => c.SolicitanteCancelacionCredito)
            .HasForeignKey(s => s.SolicitanteId_FK);

            this.HasOptional(s => s.Aprobo)
            .WithMany(c => c.AproboCancelacionCredito)
            .HasForeignKey(s => s.AproboId_FK);

            this.HasRequired(s => s.CancelacionCredito)
            .WithMany(c => c.FoliosAutorizacion)
            .HasForeignKey(s => s.SolicitudId_FK);

            this.Property(c => c.Tipo).IsRequired();
            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();


        }
    }
}
