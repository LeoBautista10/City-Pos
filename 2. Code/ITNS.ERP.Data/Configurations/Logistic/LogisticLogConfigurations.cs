using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class LogisticLogConfigurations : EntityTypeConfiguration<LogisticLog>
    {
        public LogisticLogConfigurations()
        {
            this.ToTable("Tb_LO_LogisticLog");
            this.HasKey<int>(m => m.Id);

            this.HasRequired(a => a.Logistic)
                 .WithMany(a => a.LogisticLog)
                 .HasForeignKey(a => a.Log_LogisticId_FK);

            this.HasRequired(a => a.Logistic_Status)
                 .WithMany(a => a.LogisticLog)
                 .HasForeignKey(a => a.Log_StatusId_FK);

            this.HasRequired(a => a.User)
                 .WithMany(a => a.LogisticLog)
                 .HasForeignKey(a => a.Created_User);

            this.Property(u => u.Comments).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
