namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Customer_Sales_optional : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_Cat_Customer", new[] { "Admin_UserManagerId_FK" });
            AlterColumn("dbo.Tb_Cat_Customer", "Admin_UserManagerId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Cat_Customer", "Admin_UserManagerId_FK");
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_Cat_Customer", new[] { "Admin_UserManagerId_FK" });
            AlterColumn("dbo.Tb_Cat_Customer", "Admin_UserManagerId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_Cat_Customer", "Admin_UserManagerId_FK");
        }
    }
}
