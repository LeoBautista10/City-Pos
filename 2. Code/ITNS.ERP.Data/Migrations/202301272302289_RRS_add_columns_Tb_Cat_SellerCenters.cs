namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RRS_add_columns_Tb_Cat_SellerCenters : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_SellerCenters", "ApiCode", c => c.String(nullable: false, maxLength: 30));
            AddColumn("dbo.Tb_Cat_SellerCenters", "Operator", c => c.String(nullable: false, maxLength: 30));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_SellerCenters", "Operator");
            DropColumn("dbo.Tb_Cat_SellerCenters", "ApiCode");
        }
    }
}
