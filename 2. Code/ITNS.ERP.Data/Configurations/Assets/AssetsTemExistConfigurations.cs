using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class AssetsTemExistConfigurations : EntityTypeConfiguration<AssetsTemExist>
    {
        public AssetsTemExistConfigurations()
        {
            this.ToTable("Tb_AssetsTemExist");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Assets)
                .WithMany(a => a.AssetsTemExist)
                .HasForeignKey(a => a.AssetsId_FK);

            this.HasRequired(a => a.Ori_Department)
                .WithMany(a => a.Ori_AssetsTemExist)
                .HasForeignKey(a => a.Ori_Cat_DepartmentId_FK);
             
            this.HasRequired(a => a.Des_Department)
                .WithMany(a => a.Des_AssetsTemExist)
                .HasForeignKey(a => a.Des_Cat_DepartmentId_FK);


            this.HasRequired(a => a.Ori_Location)
                .WithMany(a => a.Ori_AssetsTemExist)
                .HasForeignKey(a => a.Ori_Cat_LocationId_FK);

            this.HasRequired(a => a.Des_Location)
                .WithMany(a => a.Des_AssetsTemExist)
                .HasForeignKey(a => a.Des_Cat_LocationId_FK);


            this.HasRequired(a => a.Ori_UserManager)
                .WithMany(a => a.Ori_AssetsTemExist)
                .HasForeignKey(a => a.Ori_AssetsManagerId_FK);

            this.HasRequired(a => a.Des_UserManager)
                .WithMany(a => a.Des_AssetsTemExist)
                .HasForeignKey(a => a.Des_AssetsManagerId_FK);

            this.HasRequired(a => a.UserAutorice)
                .WithMany(a => a.Aut_AssetsTemExist)
                .HasForeignKey(a => a.Admin_UserAutoriceId_FK);

             
            this.Property(u => u.Comment).IsRequired();  
            this.Property(u => u.Autorice_Date).IsOptional();
            this.Property(u => u.Return_Date).IsOptional();
            this.Property(u => u.Active).IsRequired();


            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
