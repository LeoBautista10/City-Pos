using ITNS.ERP.Model.Credit.apis.CirculoCredito;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Credit.apis.CirculoCredito
{
    public class Cre_CirculoCreditoScoreConfiguration : EntityTypeConfiguration<Cre_CirculoCreditoScore>
    {
        public Cre_CirculoCreditoScoreConfiguration()
        {

            this.ToTable("Tb_Cre_CirculoCreditoScore");

            this.HasKey(m => m.Id);
            this.Property(c => c.NombreScore).IsOptional();
            this.Property(c => c.valor).IsOptional();

            this.HasOptional(x => x.CirculoCredito)
            .WithMany(x => x.CC_Score)
            .HasForeignKey(x => x.Cre_CirculoCredito_FK)
            .WillCascadeOnDelete(true);



            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }

    }
}
