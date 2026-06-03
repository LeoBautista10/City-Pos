using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class UserConfigurations : EntityTypeConfiguration<User>
    {
        public UserConfigurations()
        {
            this.ToTable("Tb_Admin_User");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.User_Type)
                .WithMany(a => a.User)
                .HasForeignKey(a => a.Admin_User_TypeId_FK);

            this.HasOptional(a => a.Warehouse)
                .WithMany(a => a.User)
                .HasForeignKey(a => a.WHS_WarehouseId_FK);

            this.HasOptional(a => a.Plaza)
                .WithMany(a => a.User)
                .HasForeignKey(a => a.Cat_PlazaId_FK);

            this.HasOptional(a => a.Zone)
                .WithMany(a => a.User)
                .HasForeignKey(a => a.Cat_ZoneId_FK);

            this.Property(u => u.UserName).IsRequired().HasMaxLength(120);
            this.Property(u => u.Name).IsRequired().HasMaxLength(120);
            this.Property(u => u.LastName).IsRequired().HasMaxLength(120);
            this.Property(u => u.Email).IsRequired().HasMaxLength(250);
            this.Property(u => u.PhoneNumber).IsOptional().HasMaxLength(250);
            this.Property(u => u.CellPhone).IsOptional().HasMaxLength(250);
            this.Property(u => u.NoEmployee).IsOptional().HasMaxLength(250);
            this.Property(u => u.Locked).IsRequired();
            this.Property(u => u.LockedCellPhone).IsRequired();
            //this.Property(u => u.TwoFactorEnabled).IsRequired();

            this.Property(u => u.UserImagenPath).IsOptional().HasMaxLength(120);
            this.Property(u => u.LastPasswordUpdate).IsOptional();
            this.Property(u => u.CURP).IsOptional();
            this.Property(U => U.PasswordChangeRequired).IsRequired();
            this.Property(u => u.UserBranch).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
