namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class HistoriaConsultaBuro : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_HistoriaBuro",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        CalificacionBuro = c.Decimal(nullable: false, precision: 18, scale: 2),
                        ClienteId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_Cliente", t => t.ClienteId_FK)
                .Index(t => t.ClienteId_FK);
            
            AddColumn("dbo.Tb_Cre_Cliente", "CalificacionBuro", c => c.Decimal(precision: 18, scale: 2));
            AddColumn("dbo.Tb_Cre_Cliente", "FechaConsultaBuro", c => c.DateTime());
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_HistoriaBuro", "ClienteId_FK", "dbo.Tb_Cre_Cliente");
            DropIndex("dbo.Tb_Cre_HistoriaBuro", new[] { "ClienteId_FK" });
            DropColumn("dbo.Tb_Cre_Cliente", "FechaConsultaBuro");
            DropColumn("dbo.Tb_Cre_Cliente", "CalificacionBuro");
            DropTable("dbo.Tb_Cre_HistoriaBuro");
        }
    }
}
