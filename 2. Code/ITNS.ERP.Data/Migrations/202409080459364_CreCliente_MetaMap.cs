namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CreCliente_MetaMap : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_Cliente_MetaMap",
                c => new
                    {
                        ClienteId = c.Int(nullable: false),
                        MetaMapReferenciaId = c.Int(nullable: false),
                        MetaMapReferencia = c.String(nullable: false, maxLength: 256),
                    })
                .PrimaryKey(t => new { t.ClienteId, t.MetaMapReferenciaId, t.MetaMapReferencia })
                .ForeignKey("dbo.Tb_Cre_Cliente", t => t.ClienteId)
                .ForeignKey("dbo.Tb_Cre_MetaMapReferencia", t => new { t.MetaMapReferenciaId, t.MetaMapReferencia })
                .Index(t => t.ClienteId)
                .Index(t => new { t.MetaMapReferenciaId, t.MetaMapReferencia });
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_Cliente_MetaMap", new[] { "MetaMapReferenciaId", "MetaMapReferencia" }, "dbo.Tb_Cre_MetaMapReferencia");
            DropForeignKey("dbo.Tb_Cre_Cliente_MetaMap", "ClienteId", "dbo.Tb_Cre_Cliente");
            DropIndex("dbo.Tb_Cre_Cliente_MetaMap", new[] { "MetaMapReferenciaId", "MetaMapReferencia" });
            DropIndex("dbo.Tb_Cre_Cliente_MetaMap", new[] { "ClienteId" });
            DropTable("dbo.Tb_Cre_Cliente_MetaMap");
        }
    }
}
