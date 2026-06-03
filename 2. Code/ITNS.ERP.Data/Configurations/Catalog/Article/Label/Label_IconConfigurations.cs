
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations
{
    public class Label_IconConfigurations : EntityTypeConfiguration<Label_Icon>
    {
        public Label_IconConfigurations()
        {
            this.ToTable("Tb_Cat_Label_Icon");
            this.HasKey(m => m.Id); 

            this.Property(u => u.Name).IsRequired();
            this.Property(u => u.Comment).IsOptional().HasMaxLength(120);
            this.Property(u => u.Url).IsRequired();
            this.Property(u => u.Active).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
