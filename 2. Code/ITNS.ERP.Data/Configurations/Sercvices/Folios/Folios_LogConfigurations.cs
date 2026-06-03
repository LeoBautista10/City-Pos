using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class Folios_LogConfigurations : EntityTypeConfiguration<Folios_Log>
    {
        public Folios_LogConfigurations()
        {
            this.ToTable("Tb_Sv_Folios_Log");
            this.HasKey(m => m.Id);


            this.HasRequired(a => a.Folios)
                 .WithMany(a => a.Folios_Log)
                 .HasForeignKey(a => a.FolioId_FK);

            this.HasRequired(a => a.User)
              .WithMany(a => a.Folios_Log)
              .HasForeignKey(a => a.Created_User);

            this.HasRequired(a => a.FoliosSubStatus)
                 .WithMany(a => a.Folios_Log)
                 .HasForeignKey(a => a.SubStatusFolioId_FK);

            this.Property(u => u.Comment).IsOptional();
            this.Property(c => c.AverageTime).IsOptional().HasPrecision(18, 2);



            //this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
