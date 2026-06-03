namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_ADD_ARTICLE_CREARTICLE_FK : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Article", "Cat_CreArticuloId_Fk", c => c.Int());
            CreateIndex("dbo.Tb_Cat_Article", "Cat_CreArticuloId_Fk");
            AddForeignKey("dbo.Tb_Cat_Article", "Cat_CreArticuloId_Fk", "dbo.Tb_Cre_Articulo", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_Article", "Cat_CreArticuloId_Fk", "dbo.Tb_Cre_Articulo");
            DropIndex("dbo.Tb_Cat_Article", new[] { "Cat_CreArticuloId_Fk" });
            DropColumn("dbo.Tb_Cat_Article", "Cat_CreArticuloId_Fk");
        }
    }
}
