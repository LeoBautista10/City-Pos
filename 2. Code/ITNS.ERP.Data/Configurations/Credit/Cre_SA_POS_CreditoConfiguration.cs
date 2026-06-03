using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_SA_POS_CreditoConfiguration : EntityTypeConfiguration<CreSA_POS_Credito>
    {
        public Cre_SA_POS_CreditoConfiguration() {

            this.ToTable("Tb_Cre_SA_POS_Credito");

            this.HasKey(rel => new { rel.CreditoId, rel.SA_POSId});

            this.HasRequired<CreCredito>(rel => rel.Credito)
                .WithMany(credito => credito.CreSA_POS_Credito)
                .HasForeignKey<int>(rel => rel.CreditoId);

            this.HasRequired<SA_POS>(rel => rel.SA_POS)
                .WithMany(sa_pos => sa_pos.CreSA_POS_Credito)
                .HasForeignKey<int>(rel => rel.SA_POSId);
        }
    }
}
