using ITNS.ERP.Model.Credit;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Credit.apis.CirculoCredito
{
    public class CreCirculoCreditoConfiguration : EntityTypeConfiguration<CreCirculoCredito>
    {
        public CreCirculoCreditoConfiguration()
        {

            this.ToTable("Tb_Cre_CirculoCredito");

            this.HasKey(m => m.Id);
            this.Property(c => c.FolioConsulta).IsRequired();
            this.Property(c => c.FolioConsultaOtorgante).IsRequired();
            this.Property(c => c.ClaveOtorgante).IsRequired();
            this.Property(c => c.DeclaracionesConsumidor).IsOptional();

            this.HasRequired(x => x.CC_Persona)
            .WithMany(x => x.CirculoCredito)
            .HasForeignKey(x => x.Cre_CC_Persona_FK)
            .WillCascadeOnDelete(true);

            this.HasOptional(x=>x.CC_CreCliente)
            .WithMany(x => x.CirculoCredito)
            .HasForeignKey(x => x.Cre_CC_Cliente_FK)
            .WillCascadeOnDelete(true);

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }

    }
}
