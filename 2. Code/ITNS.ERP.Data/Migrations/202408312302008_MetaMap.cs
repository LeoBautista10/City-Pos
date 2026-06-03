namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MetaMap : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_MetaMapReferencia",
                c => new
                    {
                        Id = c.Int(nullable: false),
                        Referencia = c.String(nullable: false, maxLength: 256),
                        SucursalId_FK = c.Int(),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => new { t.Id, t.Referencia });
            
            CreateTable(
                "dbo.Tb_Cre_MetaMapTransacciones",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Tipo = c.Int(nullable: false),
                        Fecha = c.DateTime(nullable: false),
                        Info = c.String(nullable: false),
                        SucursalId_FK = c.Int(),
                        MetaMapReferenciaId_FK = c.Int(),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                        MetaMapReferencia_Id = c.Int(),
                        MetaMapReferencia_Referencia = c.String(maxLength: 256),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_MetaMapReferencia", t => new { t.MetaMapReferencia_Id, t.MetaMapReferencia_Referencia })
                .Index(t => new { t.MetaMapReferencia_Id, t.MetaMapReferencia_Referencia });
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_MetaMapTransacciones", new[] { "MetaMapReferencia_Id", "MetaMapReferencia_Referencia" }, "dbo.Tb_Cre_MetaMapReferencia");
            DropIndex("dbo.Tb_Cre_MetaMapTransacciones", new[] { "MetaMapReferencia_Id", "MetaMapReferencia_Referencia" });
            DropTable("dbo.Tb_Cre_MetaMapTransacciones");
            DropTable("dbo.Tb_Cre_MetaMapReferencia");
        }
    }
}
