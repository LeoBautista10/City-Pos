using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class Kpi_ExpenseArtConfigurations : EntityTypeConfiguration<Kpi_ExpenseArt>
    {
        public Kpi_ExpenseArtConfigurations()
        {
            this.ToTable("Tb_Kpi_ExpenseArt");
            this.HasKey(m => m.Id);


            this.HasRequired(a => a.User)
        .WithMany(a => a.Kpi_ExpenseArt)
        .HasForeignKey(a => a.Created_User);

            this.HasRequired(a => a.Kpi_ExpensePO)
       .WithMany(a => a.Kpi_ExpenseArt)
       .HasForeignKey(a => a.Kpi_ExpensePOId_FK);

            this.HasRequired(a => a.Article)
       .WithMany(a => a.Kpi_ExpenseArt)
       .HasForeignKey(a => a.ArticleId_FK);

            this.Property(u => u.UnitCost).IsRequired();
            this.Property(u => u.NewUnitCost).IsRequired();
            this.Property(u => u.Type).IsRequired();
            this.Property(u => u.TotalKG).IsRequired();
            this.Property(u => u.TotalEXInv).IsRequired();


            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
