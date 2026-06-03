namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_CreArticulo_CreMarca : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_Articulo",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Codigo = c.String(nullable: false, maxLength: 15),
                        Modelo = c.String(nullable: false, maxLength: 50),
                        Activo = c.Boolean(nullable: false),
                        MarcaId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_Marca", t => t.MarcaId_FK)
                .Index(t => t.MarcaId_FK);
            
            CreateTable(
                "dbo.Tb_Cre_Marca",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Nombre = c.String(nullable: false, maxLength: 100),
                        Activo = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_Articulo", "MarcaId_FK", "dbo.Tb_Cre_Marca");
            DropIndex("dbo.Tb_Cre_Articulo", new[] { "MarcaId_FK" });
            DropTable("dbo.Tb_Cre_Marca");
            DropTable("dbo.Tb_Cre_Articulo");
        }
    }
}
