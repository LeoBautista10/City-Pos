namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Tb_TravelExpensesLog : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_TravelExpensesLog",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        TravelExpensesId_FK = c.Int(nullable: false),
                        EntryStatus = c.Int(),
                        ExitStatus = c.Int(nullable: false),
                        Comments = c.String(maxLength: 300),
                        AverageTime = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_TravelExpenses", t => t.TravelExpensesId_FK)
                .ForeignKey("dbo.Tb_Admin_User", t => t.Created_User)
                .Index(t => t.TravelExpensesId_FK)
                .Index(t => t.Created_User);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_TravelExpensesLog", "Created_User", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_TravelExpensesLog", "TravelExpensesId_FK", "dbo.Tb_TravelExpenses");
            DropIndex("dbo.Tb_TravelExpensesLog", new[] { "Created_User" });
            DropIndex("dbo.Tb_TravelExpensesLog", new[] { "TravelExpensesId_FK" });
            DropTable("dbo.Tb_TravelExpensesLog");
        }
    }
}
