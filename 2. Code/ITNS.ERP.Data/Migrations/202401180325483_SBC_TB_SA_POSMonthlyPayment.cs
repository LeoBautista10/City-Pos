namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_TB_SA_POSMonthlyPayment : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_SA_POSMonthlyPayment",
                c => new
                    {
                        SA_POSId_FK = c.Int(nullable: false),
                        Tag = c.String(nullable: false, maxLength: 250),
                        PhoneNumber = c.String(nullable: false, maxLength: 10),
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
            DropForeignKey("dbo.Tb_SA_POSMonthlyPayment", "SA_POSId_FK", "dbo.Tb_SA_POS");
            DropIndex("dbo.Tb_SA_POSMonthlyPayment", new[] { "SA_POSId_FK" });
            DropTable("dbo.Tb_SA_POSMonthlyPayment");
        }
    }
}
