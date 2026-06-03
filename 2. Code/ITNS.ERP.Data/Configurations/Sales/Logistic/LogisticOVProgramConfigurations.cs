using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class LogisticOVProgramConfigurations : EntityTypeConfiguration<LogisticOVProgram>
    {
        public LogisticOVProgramConfigurations()
        {
            this.ToTable("Tb_SA_LogisticOVProgram");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.SaleItem)
                .WithMany(a => a.LogisticOVProgram)
                .HasForeignKey(a => a.SA_SaleItemId_FK);


            this.HasRequired(a => a.User)
                .WithMany(a => a.LogisticOVProgram)
                .HasForeignKey(a => a.Created_User);

            this.Property(c => c.ProgramLoadDate).IsRequired();
            this.Property(c => c.Carrier).IsOptional();
            this.Property(c => c.Driver).IsOptional();
            this.Property(c => c.Status).IsRequired();
            this.Property(c => c.Comment).IsOptional();
            this.Property(c => c.Week).IsOptional();
            this.Property(c => c.NoCita).IsOptional();


            this.Property(c => c.BoxSend).IsOptional().HasPrecision(18, 6);
            this.Property(c => c.KgSend).IsOptional().HasPrecision(18, 6);
            this.Property(c => c.KgForBox).IsOptional().HasPrecision(18, 6);
            this.Property(c => c.BoxRecibed).IsOptional().HasPrecision(18, 6);
            this.Property(c => c.KgRecibed).IsOptional().HasPrecision(18, 6);

            this.Property(c => c.Label).IsOptional();

            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}