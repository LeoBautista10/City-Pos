using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class PlanningHeadConfigurations : EntityTypeConfiguration<PlanningHead>
    {
        public PlanningHeadConfigurations()
        {
            this.ToTable("Tb_Pln_PlanningHead");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                m.Cat_CompanyId_FK
                ,m.Folio
            }).IsUnique();

            this.HasRequired(s => s.SaleItem)
                .WithMany(c => c.PlanningHead)
                .HasForeignKey(c => c.SA_SaleItemId_FK);

            this.HasRequired(s => s.Company)
                .WithMany(c => c.PlanningHead)
                .HasForeignKey(c => c.Cat_CompanyId_FK);

            this.HasRequired(s => s.UserCreate)
                .WithMany(c => c.PlanningHead)
                .HasForeignKey(c => c.Created_User);

            this.HasOptional(s => s.PickingList)
                .WithMany(c => c.PlanningHead)
                .HasForeignKey(c => c.Pil_PickingListId_FK);


            this.Property(c => c.Production).IsOptional();
            this.Property(c => c.Folio).IsRequired();
            this.Property(c => c.ReceptionMaterial).IsOptional();
            this.Property(c => c.QtyPize).IsRequired();
            this.Property(c => c.Close).IsOptional();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}