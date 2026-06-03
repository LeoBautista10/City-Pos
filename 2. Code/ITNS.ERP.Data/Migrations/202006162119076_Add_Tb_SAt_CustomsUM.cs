namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Add_Tb_SAt_CustomsUM : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Sys_SAT_CustomsUnitMeasurement",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Code = c.String(nullable: false, maxLength: 3),
                        Description = c.String(nullable: false, maxLength: 120),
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
            DropIndex("dbo.Tb_Sys_SAT_CustomsUnitMeasurement", new[] { "Code" });
            DropTable("dbo.Tb_Sys_SAT_CustomsUnitMeasurement");
        }
    }
}
