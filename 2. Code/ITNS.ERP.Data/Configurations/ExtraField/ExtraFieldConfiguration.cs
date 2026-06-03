
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class ExtraFieldConfiguration : EntityTypeConfiguration<ExtraField>
    {
        public ExtraFieldConfiguration()
        {
            this.ToTable("Tb_Cat_ExtraField");
            this.HasKey(m => m.Id);


            this.HasRequired(a => a.Company)
                .WithMany(a => a.ExtraField)
                .HasForeignKey(a => a.Cat_CompanyId_FK);


            this.HasRequired(a => a.TypeField)
                .WithMany(a => a.ExtraField)
                .HasForeignKey(a => a.Sys_TypeFieldId_FK);

            this.Property(u => u.Code).IsRequired().HasMaxLength(120);
            this.Property(u => u.Name_MX).IsRequired().HasMaxLength(120);
            this.Property(u => u.Name_US).IsRequired().HasMaxLength(120);
            this.Property(u => u.DefaultValue).IsOptional();
            this.Property(u => u.Requerid).IsRequired();
            this.Property(u => u.Filter).IsRequired();
            this.Property(u => u.Active).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}