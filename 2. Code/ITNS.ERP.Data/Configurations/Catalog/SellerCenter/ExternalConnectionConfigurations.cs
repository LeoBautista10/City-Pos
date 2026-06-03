using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class ExternalConnectionConfigurations : EntityTypeConfiguration<ExternalConnection>
    {
        public ExternalConnectionConfigurations()
        {
            this.ToTable("Tb_Cat_ExternalConnections");
            this.HasKey(m => m.Id);


            this.HasRequired(a => a.Company)
                .WithMany(a => a.ExternalConnection)
                .HasForeignKey(a => a.Cat_CompanyId_FK);

            this.HasOptional(a => a.Customer)
                .WithMany(a => a.ExternalConnection)
                .HasForeignKey(a => a.CustomerId_FK);

            this.Property(c => c.Code).IsRequired().HasMaxLength(10);
            this.Property(c => c.Name).IsRequired().HasMaxLength(120);
            this.Property(u => u.Description).IsOptional().HasMaxLength(300);
            this.Property(c => c.Active).IsRequired();

            this.Property(u => u.Url).IsRequired();
            this.Property(u => u.PublicKey).IsRequired();
            this.Property(u => u.PrivateKey).IsRequired();

            this.Property(u => u.LastSynchronization).IsOptional();

            this.Property(u => u.ApiCode).HasMaxLength(30);
            this.Property(u => u.Operator).HasMaxLength(30);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
