
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class PackingBoxConfiguration : EntityTypeConfiguration<PackingBox>
    {
        public PackingBoxConfiguration()
        {
            this.ToTable("Tb_PB_PackingBox");
            this.HasKey<int>(m => m.Id);

            this.HasRequired((System.Linq.Expressions.Expression<System.Func<PackingBox, PackingBoxStatus>>)(c => (PackingBoxStatus)c.PackingBoxStatus))
                .WithMany(c => c.PackingBox)
                .HasForeignKey((System.Linq.Expressions.Expression<System.Func<PackingBox, int>>)(c => (int)c.PackingBoxStatusId_FK));

            this.HasRequired(c => c.PickingList)
               .WithMany(c => c.PackingBox)
               .HasForeignKey(c => c.PickingListId_FK);

            this.HasOptional(c => c.Provider)
               .WithMany(c => c.PackingBox)
               .HasForeignKey(c => c.ProviderId_FK);
             
             

            this.Property(u => u.Folio).IsOptional(); 
            this.Property(u => u.NoTracking).IsOptional().HasMaxLength(300);
            this.Property(u => u.Weight).IsOptional().HasPrecision(18, 6);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
