using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class Trav_ItemConfigurations : EntityTypeConfiguration<Trav_Item>
    {
        public Trav_ItemConfigurations()
        {
            this.ToTable("Tb_Trav_Item");
            this.HasKey(m => m.Id);


            this.HasRequired(a => a.Trav_Card)
                .WithMany(a => a.Trav_Item)
                .HasForeignKey(a => a.Trav_CardId_FK);

            this.Property(u => u.Status).IsRequired();
            this.Property(u => u.Folio).IsRequired();
            this.Property(u => u.Total).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.DateBank).IsRequired();
            this.Property(a => a.Concept).HasMaxLength(1000).IsOptional();
            this.Property(a => a.Comments).HasMaxLength(1000).IsOptional();
            this.Property(a => a.CommentsManager).HasMaxLength(1000).IsOptional();
            this.Property(u => u.AllCC).IsRequired();


            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
} 