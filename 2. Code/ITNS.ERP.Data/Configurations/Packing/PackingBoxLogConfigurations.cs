using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class PackingBoxLogConfigurations : EntityTypeConfiguration<PackingBoxLog>
    {
        public PackingBoxLogConfigurations()
        {
            this.ToTable("Tb_PB_PackingBox_Log");
            this.HasKey<int>(m => m.Id);

            this.HasRequired(a => a.PackingBox)
                 .WithMany(a => a.PackingBoxLog)
                 .HasForeignKey(a => a.PackingBoxId_FK);

            this.HasRequired(a => a.PackingBoxStatus)
                 .WithMany(a => a.PackingBoxLog)
                 .HasForeignKey(a => a.PackingBoxStatusId_FK);

            this.HasRequired(a => a.User)
                 .WithMany(a => a.PackingBoxLog)
                 .HasForeignKey(a => a.Created_User);

            this.Property(u => u.Comments).IsOptional().HasMaxLength(1000);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
