
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations
{
    public class Label_InfoConfigurations : EntityTypeConfiguration<Label_Info>
    {
        public Label_InfoConfigurations()
        {
            this.ToTable("Tb_Cat_Label_Info");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Article)
                .WithMany(a => a.Label_Info)
                .HasForeignKey(a => a.ArticleId_FK); 

            this.HasRequired(a => a.Label_Desing)
                .WithMany(a => a.Label_Info)
                .HasForeignKey(a => a.Label_DesingId_FK);


            this.Property(u => u.Den_Distin).IsRequired();
            this.Property(u => u.Den_General).IsRequired();
            this.Property(u => u.Conteint).IsRequired();
            this.Property(u => u.DirecctionProv).IsRequired();
            this.Property(u => u.DirecctionAc).IsRequired();
            this.Property(u => u.Register).IsRequired();
            this.Property(u => u.Import).IsRequired();
            this.Property(u => u.Import_String).IsOptional();
            this.Property(u => u.Leyend).IsRequired();
            this.Property(u => u.Leyend_String).IsOptional();
            this.Property(u => u.Quantity).IsRequired();
            this.Property(u => u.QuantityBox).IsOptional();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
