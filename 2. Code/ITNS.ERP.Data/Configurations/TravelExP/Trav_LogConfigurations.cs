using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class Trav_LogConfigurations : EntityTypeConfiguration<Trav_Log>
    {
        public Trav_LogConfigurations()
        {
            this.ToTable("Tb_Trav_Log");
            this.HasKey(m =>   m.Id  );
             
            this.HasRequired(a => a.Trav_Item)
                .WithMany(a => a.Trav_Log)
                .HasForeignKey(a => a.Trav_ItemId_FK);

            this.HasRequired(a => a.User)
                .WithMany(a => a.Trav_Log)
                .HasForeignKey(a => a.Admin_UserId_FK);

            this.Property(a => a.Comments).HasMaxLength(1000).IsOptional();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
        }
    }
}