
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class NotificationTemplateConfigurations : EntityTypeConfiguration<NotificationTemplate>
    {
        public NotificationTemplateConfigurations()
        {
            this.ToTable("Tb_Admin_NotificationTemplate");
            this.HasKey(m => m.Id);

            this.Property(u => u.TemplateName).IsRequired().HasMaxLength(120);
            this.Property(u => u.Description).IsRequired().HasMaxLength(300);
            this.Property(u => u.Body).IsRequired();
            this.Property(u => u.Subject).IsRequired().HasMaxLength(120);
            this.Property(u => u.SpanishLegend).IsOptional().HasMaxLength(100);
            this.Property(u => u.EnglishLegend).IsOptional().HasMaxLength(100);
            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
