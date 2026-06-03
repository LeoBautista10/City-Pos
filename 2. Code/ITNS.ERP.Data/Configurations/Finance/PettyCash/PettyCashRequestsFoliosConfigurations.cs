using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class PettyCashRequestsFoliosConfigurations : EntityTypeConfiguration<PettyCashRequestsFolios>
    {
        public PettyCashRequestsFoliosConfigurations()
        {
            this.ToTable("Tb_PettyCashRequestsFolios");
            this.HasKey(m => m.Id);

            this.HasRequired(s => s.PettyCashRequests)
               .WithMany(c => c.PettyCashRequestsFolios)
               .HasForeignKey(c => c.PettyCashRequestId_FK);

            this.HasRequired(s => s.Folios)
                .WithMany(c => c.PettyCashRequestsFolios)
                .HasForeignKey(c => c.SVC_FolioId_FK);



            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();

        }
    }
}
