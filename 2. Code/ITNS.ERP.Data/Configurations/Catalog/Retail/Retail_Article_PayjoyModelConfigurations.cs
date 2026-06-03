using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class Retail_Article_PayjoyModelConfigurations : EntityTypeConfiguration<Retail_Article_PayjoyModel>
    { 
        public Retail_Article_PayjoyModelConfigurations()
        {
            this.ToTable("Tb_Cat_Article_Retail_PayjoyModel");
            this.HasKey(m => m.Id);

            this.HasIndex(m => new
            {
                m.Cat_ArticleId_FK,
                m.Cat_Retail_PayjoyModelId_FK
            }).IsUnique();

            this.HasRequired(a => a.Article)
                .WithMany(a=> a.Retail_Article_PayjoyModel)
                .HasForeignKey(a => a.Cat_ArticleId_FK);

            this.HasRequired(b => b.Retail_PayjoyModel)
                .WithMany(b=>b.Retail_Article_PayjoyModel)
                .HasForeignKey(b => b.Cat_Retail_PayjoyModelId_FK);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
        }


    }
}
