namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_SA_POSPaymentsMethod : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_SA_POSPaymentsMethod",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SA_POSId_FK = c.Int(nullable: false),
                        Cat_RetailPaymentMethodId_FK = c.Int(nullable: false),
                        Amount = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Reference = c.String(maxLength: 120),
                        Voucher = c.String(maxLength: 250),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_RetailPaymentMethod", t => t.Cat_RetailPaymentMethodId_FK)
                .ForeignKey("dbo.Tb_SA_POS", t => t.SA_POSId_FK)
                .Index(t => t.SA_POSId_FK)
                .Index(t => t.Cat_RetailPaymentMethodId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_SA_POSPaymentsMethod", "SA_POSId_FK", "dbo.Tb_SA_POS");
            DropForeignKey("dbo.Tb_SA_POSPaymentsMethod", "Cat_RetailPaymentMethodId_FK", "dbo.Tb_Cat_RetailPaymentMethod");
            DropIndex("dbo.Tb_SA_POSPaymentsMethod", new[] { "Cat_RetailPaymentMethodId_FK" });
            DropIndex("dbo.Tb_SA_POSPaymentsMethod", new[] { "SA_POSId_FK" });
            DropTable("dbo.Tb_SA_POSPaymentsMethod");
        }
    }
}
