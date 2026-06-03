namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Tb_TravelExpensesReservationFiles : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_TravelExpensesReservationFiles",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        TravelExpensesId_FK = c.Int(nullable: false),
                        FileName = c.String(nullable: false, maxLength: 250),
                        Comments = c.String(maxLength: 250),
                        TypeFile = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_TravelExpenses", t => t.TravelExpensesId_FK)
                .Index(t => t.TravelExpensesId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_TravelExpensesReservationFiles", "TravelExpensesId_FK", "dbo.Tb_TravelExpenses");
            DropIndex("dbo.Tb_TravelExpensesReservationFiles", new[] { "TravelExpensesId_FK" });
            DropTable("dbo.Tb_TravelExpensesReservationFiles");
        }
    }
}
