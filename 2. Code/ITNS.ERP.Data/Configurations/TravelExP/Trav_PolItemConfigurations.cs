using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class Trav_PolItemConfigurations : EntityTypeConfiguration<Trav_PolItem>
    {
        public Trav_PolItemConfigurations()
        {
            this.ToTable("Tb_Trav_PolItem");
            this.HasKey(m => new { m.Trav_ItemId_FK,m.Trav_PolGroupId_FK});


            this.HasRequired(a => a.Trav_Item)
                .WithMany(a => a.Trav_PolItem)
                .HasForeignKey(a => a.Trav_ItemId_FK);

            this.HasRequired(a => a.Trav_PolGroup)
                .WithMany(a => a.Trav_PolItem)
                .HasForeignKey(a => a.Trav_PolGroupId_FK);

        }
    }
}