using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class ANP_ProcessConfigurations : EntityTypeConfiguration<ANP_Process>
    {
        public ANP_ProcessConfigurations()
        {
            this.ToTable("Tb_ANP_ApprovalNewProducts_Process");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.TypePacking)
              .WithMany(a => a.ANP_Process)
              .HasForeignKey(a => a.TypePackingId_FK);

            this.HasRequired(a => a.ANP)
              .WithMany(a => a.ANP_Process)
              .HasForeignKey(a => a.ANP_ApprovalNewProductsId_FK);


            this.Property(u => u.FolioInstructionProcess).IsOptional();
            this.Property(u => u.TypeProcess).IsOptional();
            this.Property(u => u.QuantityPacking).IsOptional();
            this.Property(u => u.ReleaseDate).IsOptional();
            this.Property(u => u.Observation).IsOptional().HasMaxLength(300);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
