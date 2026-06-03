using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
   public class Folios_Log_BreathalyserConfigurations : EntityTypeConfiguration<Folios_Log_Breathalyser>
    {
        public Folios_Log_BreathalyserConfigurations()
        {
            this.ToTable("Tb_Sv_Folios_Log_Breathalyser");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Folios_Log)
                 .WithMany(a => a.Folios_Log_Breathalyser)
                 .HasForeignKey(a => a.FolioLogId_FK);

            this.HasRequired(a => a.Folios_Breathalyser)
                 .WithMany(a => a.Folios_Log_Breathalysers)
                 .HasForeignKey(a => a.FolioBreathalyserId_FK);

            this.Property(a => a.EntryStatus).IsOptional();
            this.Property(a => a.ExitStatus).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
