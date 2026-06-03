using ITNS.ERP.Model.Credit.apis.MetaMap;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Credit.apis.MetaMap
{
    class Cre_MetaMapLogConfiguration : EntityTypeConfiguration<Cre_MetaMapLog>
    {
        public Cre_MetaMapLogConfiguration()
        {
            this.ToTable("Tb_Cre_MetaMapLog");

            this.HasKey(m => m.Id);


            this.Property(c => c.Info).IsRequired();
            this.Property(c => c.Fecha).IsRequired();
            this.Property(c => c.VerificationId).IsOptional().HasMaxLength(40);
            this.Property(c => c.VerificationStatus).IsOptional().HasMaxLength(50);
            this.Property(c => c.WorkFlowId).IsOptional().HasMaxLength(40);
            this.Property(c => c.IdentityId).IsOptional().HasMaxLength(40);
            this.Property(c => c.MetaMapIdReferencia).IsOptional();
            this.Property(c => c.MetaMapReferencia).IsOptional();


            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
