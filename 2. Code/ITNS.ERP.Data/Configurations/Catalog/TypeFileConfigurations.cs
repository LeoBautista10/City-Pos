using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations
{
    class TypeFileConfigurations : EntityTypeConfiguration<TypeFile>
    {

        public TypeFileConfigurations()
        {

            this.ToTable("Tb_Cat_TypeFile");
            this.HasKey(m => m.Id);

            this.HasIndex(m => new
            {
                m.Cat_CompanyId_FK
                ,
                m.Name
                ,
                m.Code
            }).IsUnique();

            this.HasRequired(a => a.Company)
                .WithMany(a => a.TypeFile)
                .HasForeignKey(a => a.Cat_CompanyId_FK);


            this.Property(c => c.Code).IsRequired().HasMaxLength(10);
            this.Property(c => c.Name).IsRequired().HasMaxLength(120);
            this.Property(c => c.SendEmail).IsRequired();
            this.Property(c => c.Emails).IsOptional().HasMaxLength(1000);
            this.Property(u => u.Description).IsOptional().HasMaxLength(300);
            this.Property(c => c.Active).IsRequired();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
