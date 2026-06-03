namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_ConexionesAPI : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_Cat_SellerCenters", new[] { "CustomerId_FK" });
            AlterColumn("dbo.Tb_Cat_SellerCenters", "CustomerId_FK", c => c.Int());
            AlterColumn("dbo.Tb_Cat_SellerCenters", "ApiCode", c => c.String(maxLength: 30));
            AlterColumn("dbo.Tb_Cat_SellerCenters", "Operator", c => c.String(maxLength: 30));
            CreateIndex("dbo.Tb_Cat_SellerCenters", "CustomerId_FK");
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_Cat_SellerCenters", new[] { "CustomerId_FK" });
            AlterColumn("dbo.Tb_Cat_SellerCenters", "Operator", c => c.String(nullable: false, maxLength: 30));
            AlterColumn("dbo.Tb_Cat_SellerCenters", "ApiCode", c => c.String(nullable: false, maxLength: 30));
            AlterColumn("dbo.Tb_Cat_SellerCenters", "CustomerId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_Cat_SellerCenters", "CustomerId_FK");
        }
    }
}
