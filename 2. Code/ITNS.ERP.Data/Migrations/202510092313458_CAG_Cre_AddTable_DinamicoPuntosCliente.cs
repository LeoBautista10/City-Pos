namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_Cre_AddTable_DinamicoPuntosCliente : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_DinamicoPuntosCliente",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cre_PonderacionCliente_FK = c.Int(nullable: false),
                        TipoValor = c.Int(nullable: false),
                        Valor = c.Int(nullable: false),
                        Puntos = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_DinamicoPonderacionCliente", t => t.Cre_PonderacionCliente_FK)
                .Index(t => t.Cre_PonderacionCliente_FK);
            
            AlterColumn("dbo.Tb_Cre_DinamicoPonderacionCliente", "Ponderacion", c => c.Decimal(nullable: false, precision: 18, scale: 2));
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_DinamicoPuntosCliente", "Cre_PonderacionCliente_FK", "dbo.Tb_Cre_DinamicoPonderacionCliente");
            DropIndex("dbo.Tb_Cre_DinamicoPuntosCliente", new[] { "Cre_PonderacionCliente_FK" });
            AlterColumn("dbo.Tb_Cre_DinamicoPonderacionCliente", "Ponderacion", c => c.Int(nullable: false));
            DropTable("dbo.Tb_Cre_DinamicoPuntosCliente");
        }
    }
}
