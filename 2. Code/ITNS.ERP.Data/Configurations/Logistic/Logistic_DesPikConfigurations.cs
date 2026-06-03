using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
   public class Logistic_DesPikConfigurations : EntityTypeConfiguration<Logistic_DesPik>
    {
        public Logistic_DesPikConfigurations()
        {
            this.ToTable("Tb_LO_DesPik");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Logistic_Destiny)
              .WithMany(a => a.Logistic_DesPik)
              .HasForeignKey(a => a.Logistic_DestinyId_FK);

            this.HasRequired(a => a.PickingList)
              .WithMany(a => a.Logistic_DesPik)
              .HasForeignKey(a => a.PIK_PickingListId_FK);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}