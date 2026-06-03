using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class Logistic_DesTransConfigurations : EntityTypeConfiguration<Logistic_DesTrans>
    {
        public Logistic_DesTransConfigurations()
        {
            this.ToTable("Tb_LO_DesTrans");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Logistic_Destiny)
              .WithMany(a => a.Logistic_DesTrans)
              .HasForeignKey(a => a.Logistic_DestinyId_FK);

            this.HasRequired(a => a.Transfer)
              .WithMany(a => a.Logistic_DesTrans)
              .HasForeignKey(a => a.TransferId_FK);  

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}