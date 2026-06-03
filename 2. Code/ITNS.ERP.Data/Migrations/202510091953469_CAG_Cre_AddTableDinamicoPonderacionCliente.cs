namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_Cre_AddTableDinamicoPonderacionCliente : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_DinamicoPonderacionCliente",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cre_Dinamico_FK = c.Int(nullable: false),
                        Tipo = c.Int(nullable: false),
                        Ponderacion = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_Dinamico", t => t.Cre_Dinamico_FK)
                .Index(t => t.Cre_Dinamico_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_DinamicoPonderacionCliente", "Cre_Dinamico_FK", "dbo.Tb_Cre_Dinamico");
            DropIndex("dbo.Tb_Cre_DinamicoPonderacionCliente", new[] { "Cre_Dinamico_FK" });
            DropTable("dbo.Tb_Cre_DinamicoPonderacionCliente");
        }
    }
}
