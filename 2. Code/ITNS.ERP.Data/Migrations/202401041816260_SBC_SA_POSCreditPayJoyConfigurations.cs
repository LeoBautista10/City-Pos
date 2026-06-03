namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_SA_POSCreditPayJoyConfigurations : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_SA_POSCreditPayJoy",
                c => new
                    {
                        SA_POSId_FK = c.Int(nullable: false),
                        Folio = c.String(nullable: false, maxLength: 120),
                        DownPaymentAmount = c.Decimal(nullable: false, precision: 18, scale: 6),
                        WeeklyAmount = c.Decimal(nullable: false, precision: 18, scale: 6),
                        TotalAmount = c.Decimal(nullable: false, precision: 18, scale: 6),
                        WeeksToSettlePayment = c.Int(nullable: false),
                        TAG = c.String(maxLength: 250),
                        IMEI = c.String(maxLength: 250),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.SA_POSId_FK)
                .ForeignKey("dbo.Tb_SA_POS", t => t.SA_POSId_FK)
                .Index(t => t.SA_POSId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_SA_POSCreditPayJoy", "SA_POSId_FK", "dbo.Tb_SA_POS");
            DropIndex("dbo.Tb_SA_POSCreditPayJoy", new[] { "SA_POSId_FK" });
            DropTable("dbo.Tb_SA_POSCreditPayJoy");
        }
    }
}
