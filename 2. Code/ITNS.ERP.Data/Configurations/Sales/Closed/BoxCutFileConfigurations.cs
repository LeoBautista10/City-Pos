using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class BoxCutFileConfigurations : EntityTypeConfiguration<BoxCutFile>
    {
        public BoxCutFileConfigurations()
        {
            this.ToTable("Tb_POS_BoxCutFile");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.BoxCut)
                .WithMany(a => a.BoxCutFile)
                .HasForeignKey(a => a.POS_BoxCutId_FK);


            this.Property(c => c.Name).IsRequired();

            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}