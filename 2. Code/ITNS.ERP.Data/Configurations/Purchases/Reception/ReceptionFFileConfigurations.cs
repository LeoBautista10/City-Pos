using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class ReceptionFFileConfigurations : EntityTypeConfiguration<ReceptionFFile>
    {
        public ReceptionFFileConfigurations()
        {
            this.ToTable("Tb_RE_ReceptionFFile");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Reception)
                .WithMany(a => a.ReceptionFFile)
                .HasForeignKey(a => a.RE_ReceptionId_FK);

            this.Property(u => u.Name).IsRequired();


            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
