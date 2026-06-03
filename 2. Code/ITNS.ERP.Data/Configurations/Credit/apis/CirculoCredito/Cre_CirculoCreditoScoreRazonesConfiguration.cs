using ITNS.ERP.Model.Credit.apis.CirculoCredito;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Credit.apis.CirculoCredito
{
    public class Cre_CirculoCreditoScoreRazonesConfiguration : EntityTypeConfiguration<Cre_CirculoCreditoScoreRazones>
    {
        public Cre_CirculoCreditoScoreRazonesConfiguration()
        {

            this.ToTable("Tb_Cre_CirculoCreditoScoreRazones");

            this.HasKey(m => m.Id);

            this.HasOptional(x => x.CC_Razones)
            .WithMany(x => x.CC_ScoreRazones)
            .HasForeignKey(x => x.Cre_Cat_CC_Razones_FK)
            .WillCascadeOnDelete(true);

            this.HasOptional(x => x.CC_Score)
            .WithMany(x => x.CC_Razones)
            .HasForeignKey(x => x.Cre_CC_Score_FK)
            .WillCascadeOnDelete(true);



            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }

    }
}
