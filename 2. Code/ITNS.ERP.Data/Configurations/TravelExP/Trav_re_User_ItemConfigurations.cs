using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class Trav_re_User_ItemConfigurations : EntityTypeConfiguration<Trav_re_User_Item>
    {
        public Trav_re_User_ItemConfigurations()
        {
            this.ToTable("Tb_Trav_Re_User_Item");
            this.HasKey(m => new { m.Trav_ItemId_FK, m.Admin_UserId_FK});


            this.HasRequired(a => a.Trav_Item)
                .WithMany(a => a.Trav_re_User_Item)
                .HasForeignKey(a => a.Trav_ItemId_FK);

            this.HasRequired(a => a.User)
                .WithMany(a => a.Trav_re_User_Item)
                .HasForeignKey(a => a.Admin_UserId_FK);

            this.Property(u => u.Status).IsRequired(); 
            this.Property(u => u.Total).IsRequired().HasPrecision(18, 6); 
        }
    }
}