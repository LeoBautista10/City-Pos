
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class SubGroupConfigurations : EntityTypeConfiguration<SubGroup>
    {
        public SubGroupConfigurations()
        {
            this.ToTable("Tb_Cat_SubGroup");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                m.Cat_CompanyId_FK
                ,m.Code
            }).IsUnique();

            this.HasRequired(a => a.Company)
                .WithMany(a => a.SubGroup)
                .HasForeignKey(a => a.Cat_CompanyId_FK);

            this.HasRequired(a => a.Group)
                .WithMany(a => a.SubGroup)
                .HasForeignKey(a => a.Cat_GroupId_FK);

            this.HasOptional(a => a.Account)
                .WithMany(a => a.SubGroup)
                .HasForeignKey(a => a.Cat_AccountId_FK);

            this.HasOptional(a => a.GroupDays)
              .WithMany(a => a.SubGroup)
              .HasForeignKey(a => a.Cat_SysGroupDaysId_FK);

            this.HasOptional(a => a.AccountEx)
                .WithMany(a => a.SubGroupEx)
                .HasForeignKey(a => a.Cat_AccountExId_FK);

            this.Property(u => u.Code).IsRequired().HasMaxLength(20);
            this.Property(u => u.Name).IsRequired().HasMaxLength(120);
            this.Property(u => u.Description).IsOptional().HasMaxLength(300);
            this.Property(u => u.Active).IsRequired();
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