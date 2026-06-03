namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_TB_SA_POSSwapPayJoyConfigurations : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_SA_POSSwapPayJoy",
                c => new
                    {
                        SA_POSId_FK = c.Int(nullable: false),
                        TAG = c.String(maxLength: 250),
                        ReasonForReturn = c.String(maxLength: 300),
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
            DropForeignKey("dbo.Tb_SA_POSSwapPayJoy", "SA_POSId_FK", "dbo.Tb_SA_POS");
            DropIndex("dbo.Tb_SA_POSSwapPayJoy", new[] { "SA_POSId_FK" });
            DropTable("dbo.Tb_SA_POSSwapPayJoy");
        }
    }
}
