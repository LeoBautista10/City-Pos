namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_CreArticuloPrecio : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_ArticuloPrecio",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Codigo = c.String(nullable: false, maxLength: 25),
                        Precio = c.Decimal(precision: 18, scale: 2),
                        ArticuloId_FK = c.Int(nullable: false),
                        SocioId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_Articulo", t => t.ArticuloId_FK)
                .ForeignKey("dbo.Tb_Cre_Socio", t => t.SocioId_FK)
                .Index(t => t.ArticuloId_FK)
                .Index(t => t.SocioId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_ArticuloPrecio", "SocioId_FK", "dbo.Tb_Cre_Socio");
            DropForeignKey("dbo.Tb_Cre_ArticuloPrecio", "ArticuloId_FK", "dbo.Tb_Cre_Articulo");
            DropIndex("dbo.Tb_Cre_ArticuloPrecio", new[] { "SocioId_FK" });
            DropIndex("dbo.Tb_Cre_ArticuloPrecio", new[] { "ArticuloId_FK" });
            DropTable("dbo.Tb_Cre_ArticuloPrecio");
        }
    }
}
