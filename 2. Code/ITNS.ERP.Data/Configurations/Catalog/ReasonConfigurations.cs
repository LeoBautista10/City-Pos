
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class ReasonConfigurations : EntityTypeConfiguration<Reason>
    {
        public ReasonConfigurations()
        {
            this.ToTable("Tb_Cat_Reason");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                 m.Cat_CompanyId_FK
                ,m.Code
                ,m.Group
            }).IsUnique();

            this.HasRequired(a => a.Company)
                .WithMany(a => a.Reason)
                .HasForeignKey(a => a.Cat_CompanyId_FK);

            this.Property(u => u.Code).IsRequired().HasMaxLength(20);
            this.Property(u => u.Name).IsRequired().HasMaxLength(120);
            this.Property(u => u.Group).IsRequired();
            this.Property(u => u.Active).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}