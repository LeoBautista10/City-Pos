namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Discount_required : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Cat_Discounts", "Description", c => c.String(maxLength: 300));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cat_Discounts", "Description", c => c.String(nullable: false, maxLength: 300));
        }
    }
}
