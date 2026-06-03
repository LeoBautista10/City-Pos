using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class ArticleFileConfigurations : EntityTypeConfiguration<ArticleFile>
    {
        public ArticleFileConfigurations()
        {
            this.ToTable("Tb_Cat_Article_File");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Item)
                .WithMany(a => a.ArticleFile)
                .HasForeignKey(a => a.ItemId_Fk);


            this.Property(c => c.Name).IsRequired();

            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
