using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class ParameterConfigurations : EntityTypeConfiguration<Parameter>
    {
        public ParameterConfigurations()
        {
            this.ToTable("Tb_Admin_Parameter");
            this.HasKey(m => m.Id);

            this.HasRequired(c => c.CreatedUser)
                .WithMany(c => c.ParameterCreate)
                .HasForeignKey(c => c.Created_User)
                .WillCascadeOnDelete(false);

            this.HasOptional(c => c.ModifiedUser)
                .WithMany(c => c.ParameterUpdate)
                .HasForeignKey(c => c.Modified_User)
                .WillCascadeOnDelete(false);


            this.Property(u => u.Category).IsRequired().HasMaxLength(120);
            this.Property(u => u.Name).IsRequired().HasMaxLength(120);
            this.Property(u => u.Description).IsRequired().HasMaxLength(300);
            this.Property(u => u.Encrypt).IsRequired();
            this.Property(u => u.Value).IsRequired();

            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
