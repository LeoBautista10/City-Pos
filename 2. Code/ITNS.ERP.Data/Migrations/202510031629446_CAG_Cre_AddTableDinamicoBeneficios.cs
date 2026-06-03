namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_Cre_AddTableDinamicoBeneficios : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_DinamicoBeneficios",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cre_Dinamico_FK = c.Int(nullable: false),
                        Valor = c.Int(nullable: false),
                        Enganche = c.Int(nullable: false),
                        Intereses = c.Int(nullable: false),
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
            DropForeignKey("dbo.Tb_Cre_DinamicoBeneficios", "Cre_Dinamico_FK", "dbo.Tb_Cre_Dinamico");
            DropIndex("dbo.Tb_Cre_DinamicoBeneficios", new[] { "Cre_Dinamico_FK" });
            DropTable("dbo.Tb_Cre_DinamicoBeneficios");
        }
    }
}
