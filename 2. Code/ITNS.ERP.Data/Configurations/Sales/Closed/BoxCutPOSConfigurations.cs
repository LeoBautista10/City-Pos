using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class BoxCutPOSConfigurations : EntityTypeConfiguration<BoxCutPOS>
    {
        public BoxCutPOSConfigurations()
        {
            this.ToTable("Tb_POS_BoxCutPOS");
            this.HasKey(m => new { m.POS_BoxCutId_FK, m.SA_POSId_FK });

            this.HasRequired(a => a.BoxCut)
                .WithMany(a => a.BoxCutPOS)
                .HasForeignKey(a => a.POS_BoxCutId_FK);

            this.HasRequired(a => a.SA_POS)
                .WithMany(a => a.BoxCutPOS)
                .HasForeignKey(a => a.SA_POSId_FK);   
        }
    }
}