
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class CompanyStructureConfigurations : EntityTypeConfiguration<CompanyStructure>
    {
        public CompanyStructureConfigurations()
        {
            this.ToTable("Tb_Cat_CompanyStructure");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                m.Cat_CompanyId_FK
                ,m.Cat_LocationId_FK
                ,m.Cat_DepartmentId_FK
            }).IsUnique();

            this.HasRequired(a => a.Company)
                .WithMany(a => a.CompanyStructure)
                .HasForeignKey(a => a.Cat_CompanyId_FK);

            this.HasRequired(a => a.Location)
                .WithMany(a => a.CompanyStructure)
                .HasForeignKey(a => a.Cat_LocationId_FK);

            this.HasRequired(a => a.Department)
                .WithMany(a => a.CompanyStructure)
                .HasForeignKey(a => a.Cat_DepartmentId_FK);

            this.HasRequired(a => a.User)
                .WithMany(a => a.CompanyStructure)
                .HasForeignKey(a => a.Admin_UserId_FK);

            this.Property(u => u.Active).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
