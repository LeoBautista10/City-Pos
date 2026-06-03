using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class Contract_FileConfigurations : EntityTypeConfiguration<Contract_File>
    {
        public Contract_FileConfigurations()
    {
        this.ToTable("Tb_Sv_Contract_File");
        this.HasKey<int>(m => m.Id);

            //this.HasRequired(a => a.Contract)
            //     .WithMany(a => a.Contract_File)
            //     .HasForeignKey(a => a.ContractId_FK);

            this.HasRequired(a => a.Contract_Series)
             .WithMany(a => a.Contract_File)
             .HasForeignKey(a => a.Contract_SeriesId_FK);

            this.Property(u => u.Name).IsRequired();
        this.Property(u => u.Comment).IsRequired(); 

        this.Property(u => u.Created_User).IsRequired();
        this.Property(u => u.Created_Date).IsRequired();
        this.Property(c => c.Modified_User).IsOptional();
        this.Property(c => c.Modified_Date).IsOptional();
    }
}
}
