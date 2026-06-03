using ITNS.ERP.Model.Credit.apis.Bird;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Credit.apis.Bird
{
    class Cre_BirdMensajesConfiguration : EntityTypeConfiguration<Cre_BirdMensajes>
    {
        public Cre_BirdMensajesConfiguration()
        {

            this.ToTable("Tb_Cre_BirdMensajes");

            this.HasKey(m => m.Id);


            this.Property(c => c.ProjectId).IsRequired().HasMaxLength(200);
            this.Property(c => c.VersionId).IsRequired().HasMaxLength(200);


            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
