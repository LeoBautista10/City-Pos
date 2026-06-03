using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class SA_POS_LogConfigurations : EntityTypeConfiguration<SA_POS_Log>
    {
        public SA_POS_LogConfigurations()
        {
            this.ToTable("Tb_SA_POS_Log");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.SA_POS)
                 .WithMany(a => a.SA_POS_Log)
                 .HasForeignKey(a => a.SA_POSId_FK);

            this.Property(u => u.OldValue).IsRequired().HasMaxLength(60);
            this.Property(u => u.NewValue).IsRequired().HasMaxLength(60);
            this.Property(u => u.TypeChageLog).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();

        }


    }
}
