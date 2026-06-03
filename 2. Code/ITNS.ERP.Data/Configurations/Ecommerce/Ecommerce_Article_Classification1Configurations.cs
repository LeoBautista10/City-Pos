using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class Ecommerce_Article_Classification1Configurations : EntityTypeConfiguration<Ecommerce_Article_Classification1>
    {
        public Ecommerce_Article_Classification1Configurations()
        {
            this.ToTable("Tb_Ecommerce_Article_Classification1");
            this.HasKey(m => m.Id);

            this.HasIndex(m => new
            {
                m.Ecommerce_Cat_ArticleId_FK
                ,
                m.Cat_ArticleId_FK
                ,
                m.Cat_Classification_1Id_FK
            }).IsUnique();

            // Ecommerce Article
            

            this.HasRequired(a => a.EcommerceArticle)
           .WithMany(a => a.Ecommerce_Article_Classification1)
           .HasForeignKey(a => a.Ecommerce_Cat_ArticleId_FK);

            // Article (ERP)
            HasRequired(x => x.Article)
                .WithMany()
                .HasForeignKey(x => x.Cat_ArticleId_FK)
                .WillCascadeOnDelete(false);

            // Classification 1 (COLOR)
            HasRequired(x => x.Ecommerce_Classification_1)
                 .WithMany()
                 .HasForeignKey(x => x.Cat_Classification_1Id_FK)
                 .WillCascadeOnDelete(false);

            this.Property(u => u.Existence).IsRequired();


            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
