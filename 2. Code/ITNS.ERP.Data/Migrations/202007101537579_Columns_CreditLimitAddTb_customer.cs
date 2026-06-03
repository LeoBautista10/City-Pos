namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Columns_CreditLimitAddTb_customer : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Customer", "CreditLimit", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_Cat_Customer", "CreditLimitValue", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AddColumn("dbo.Tb_Cat_Customer", "CreditUsed", c => c.Decimal(nullable: false, precision: 18, scale: 2));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_Customer", "CreditUsed");
            DropColumn("dbo.Tb_Cat_Customer", "CreditLimitValue");
            DropColumn("dbo.Tb_Cat_Customer", "CreditLimit");
        }
    }
}
    