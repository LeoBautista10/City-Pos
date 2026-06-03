using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class StateConfigurations: EntityTypeConfiguration<State>
    {
        public StateConfigurations()
        {
            this.ToTable("Tb_Cat_State");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                m.Cat_CountryId_FK
                ,m.Code
            }).IsUnique();

            this.HasRequired(s => s.Country)
               .WithMany(c => c.State)
               .HasForeignKey(c => c.Cat_CountryId_FK);


            this.Property(c => c.Code).IsRequired().HasMaxLength(20);
            this.Property(c => c.Name).IsRequired().HasMaxLength(120);
            this.Property(c => c.Abbreviated).IsRequired().HasMaxLength(12);
            this.Property(c => c.Active).IsRequired();
            this.Property(c => c.CustomCode).HasMaxLength(5).IsRequired();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
