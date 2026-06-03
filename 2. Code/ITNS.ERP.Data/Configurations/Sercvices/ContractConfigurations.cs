using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class ContractConfigurations : EntityTypeConfiguration<Contract>
    {
        public ContractConfigurations()
        {
            this.ToTable("Tb_Sv_Contract");
            this.HasKey(m => m.Id);
            //this.HasIndex(m => new
            //{
            //    m.Companyd_FK
            //    ,
            //    m.NoContract
            //}).IsUnique();

            this.HasRequired(a => a.Company)
                .WithMany(a => a.Contract)
                .HasForeignKey(a => a.Companyd_FK);

            this.HasRequired(a => a.TypeContract)
                .WithMany(a => a.Contract)
                .HasForeignKey(a => a.TypeContractId_FK);

            this.HasRequired(a => a.Customer)
                .WithMany(a => a.Contract)
                .HasForeignKey(a => a.CustomerId_FK);

           

            this.HasRequired(a => a.ContractStatus)
                .WithMany(a => a.Contract)
                .HasForeignKey(a => a.ContractStatusId_FK);

            this.Property(u => u.NoContract).IsRequired().HasMaxLength(200);
            this.Property(u => u.StartDate).IsRequired() ;
            this.Property(u => u.EndDate).IsOptional() ;
            this.Property(u => u.PreventiveVisits).IsRequired() ;
            this.Property(u => u.CorrectVisits).IsRequired();
             
             

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
