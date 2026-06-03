
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations
{
    public class Label_DesingConfigurations : EntityTypeConfiguration<Label_Desing>
    {
        public Label_DesingConfigurations()
        {
            this.ToTable("Tb_Cat_Label_Desing");
            this.HasKey(m => m.Id); 

            this.Property(u => u.TemplateName).IsRequired();
            this.Property(u => u.Description).IsOptional().HasMaxLength(120);
            this.Property(u => u.Body).IsRequired();
            this.Property(u => u.Active).IsRequired();

            this.Property(u => u.Heigth).IsRequired();
            this.Property(u => u.Width).IsRequired();
            this.Property(u => u.MarginX).IsRequired();
            this.Property(u => u.MarginY).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
