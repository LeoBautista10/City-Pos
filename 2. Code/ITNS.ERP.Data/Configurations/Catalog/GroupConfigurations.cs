
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class GroupConfigurations : EntityTypeConfiguration<Group>
    {
        public GroupConfigurations()
        {
            this.ToTable("Tb_Cat_Group");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                m.Cat_CompanyId_FK
                ,m.Code
            }).IsUnique();

            this.HasRequired(a => a.Company)
                .WithMany(a => a.Group)
                .HasForeignKey(a => a.Cat_CompanyId_FK);

            this.HasOptional(a => a.GroupDays)
               .WithMany(a => a.Group)
               .HasForeignKey(a => a.Cat_SysGroupDaysId_FK);

            this.HasOptional(m => m.RetailDownPaymentPercentages)
              .WithRequired(m => m.Group);

            this.Property(u => u.Code).IsRequired().HasMaxLength(20);
            this.Property(u => u.Name).IsRequired().HasMaxLength(120);
            this.Property(u => u.Description).IsOptional().HasMaxLength(300);
            this.Property(u => u.Active).IsRequired();
            this.Property(u => u.SuggestPriceOnRequest).IsRequired();
            this.Property(u => u.Auditoria).IsRequired();
            this.Property(u => u.Result).IsRequired();
            this.Property(u => u.PreInventory).IsRequired();

           

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}