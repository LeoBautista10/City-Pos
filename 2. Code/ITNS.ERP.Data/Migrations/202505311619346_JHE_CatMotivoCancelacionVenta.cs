namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_CatMotivoCancelacionVenta : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_CatMotivoVentaCancelada",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Code = c.String(nullable: false, maxLength: 3),
                        CausaCancelacion = c.String(nullable: false, maxLength: 500),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Tb_Cre_CatMotivoVentaCancelada");
        }
    }
}
