
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class RequisitionConfigurations : EntityTypeConfiguration<Requisition>
    {
        public RequisitionConfigurations()
        {
            this.ToTable("Tb_Req_Requisition");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                m.Cat_CompanyId_FK
                ,m.Folio
            });

            this.HasRequired(a => a.PurchaseStatus)
                .WithMany(a => a.Requisition)
                .HasForeignKey(a => a.Sys_PurchaseStatusId_FK);

            this.HasRequired(a => a.Company)
                .WithMany(a => a.Requisition)
                .HasForeignKey(a => a.Cat_CompanyId_FK);

            this.HasRequired(a => a.Location)
                .WithMany(a => a.Requisition)
                .HasForeignKey(a => a.Cat_LocationId_FK);

            this.HasRequired(a => a.Department)
                .WithMany(a => a.Requisition)
                .HasForeignKey(a => a.Cat_DepartmentId_FK);

            this.HasRequired(a => a.Group)
                .WithMany(a => a.Requisition)
                .HasForeignKey(a => a.Cat_GroupId_FK);

            this.HasRequired(a => a.User_Created_User)
                .WithMany(a => a.Req_Created_User)
                .HasForeignKey(a => a.Created_User);

            this.HasOptional(a => a.User_Authorized_User)
                .WithMany(a => a.Req_Authorized_User)
                .HasForeignKey(a => a.Authorized_Admin_UserId_FK);

            this.HasOptional(a => a.Sale)
                .WithMany(a => a.Requisition)
                .HasForeignKey(a => a.SA_SaleId_FK);

            this.Property(u => u.Folio).IsRequired();
            this.Property(u => u.RequiredDate).IsRequired();
            this.Property(u => u.OrderReference).IsRequired();
            this.Property(u => u.Observations).IsOptional().HasMaxLength(300);
            this.Property(u => u.Authorized_Date).IsOptional();
            this.Property(u => u.Authorized_Comments).IsOptional().HasMaxLength(300);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}