using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class FoliosConfigurations : EntityTypeConfiguration<Folios>
    {
        public FoliosConfigurations()
        {
            this.ToTable("Tb_Sv_Folios");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Company)
                .WithMany(a => a.Folios)
                .HasForeignKey(a => a.CompanyId_FK);

            this.HasOptional(a => a.Channel)
                .WithMany(a => a.Folios)
                .HasForeignKey(a => a.ChannelId_FK);

            this.HasOptional(a => a.TypeService)
                .WithMany(a => a.Folios)
                .HasForeignKey(a => a.Type_ServiceId_FK);

            
            this.HasOptional(a => a.Contract_Series)
                .WithMany(a => a.Folios)
                .HasForeignKey(a => a.Contract_SeriesId_Fk);

            this.HasOptional(a => a.Estatus)
                .WithMany(a => a.Folios)
                .HasForeignKey(a => a.EstatusId_Fk);

            this.HasOptional(a => a.SubEstatus)
                .WithMany(a => a.Folios)
                .HasForeignKey(a => a.SubEstatusId_Fk);

            this.HasOptional(a => a.Customer)
                .WithMany(a => a.Folios)
                .HasForeignKey(a => a.Cat_CustomerId_FK);

            this.HasRequired(a => a.User)
                .WithMany(a => a.Folios)
                .HasForeignKey(a => a.Created_User);

            this.Property(u => u.Folio).IsRequired();
            this.Property(u => u.Full_Name).IsRequired().HasMaxLength(300);
            this.Property(u => u.Phone).IsRequired();
            this.Property(u => u.Email).IsRequired();

            this.Property(u => u.Full_NameCustomer).IsOptional().HasMaxLength(300);
            this.Property(u => u.Comment).IsOptional();
            this.Property(u => u.Initial_Diagnostic).IsOptional();
            
            this.Property(u => u.ResponsibleDepartment).IsRequired();


            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();


        }
    }
}
