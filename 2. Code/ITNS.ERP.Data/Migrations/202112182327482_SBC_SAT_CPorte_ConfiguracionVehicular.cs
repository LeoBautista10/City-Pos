namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_SAT_CPorte_ConfiguracionVehicular : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Sys_SAT_CPorte_ConfiguracionVehicular",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Code = c.String(nullable: false, maxLength: 5),
                        Name = c.String(),
                        Description = c.String(nullable: false, maxLength: 250),
                        Active = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Code, unique: true);
            
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_Sys_SAT_CPorte_ConfiguracionVehicular", new[] { "Code" });
            DropTable("dbo.Tb_Sys_SAT_CPorte_ConfiguracionVehicular");
        }
    }
}
