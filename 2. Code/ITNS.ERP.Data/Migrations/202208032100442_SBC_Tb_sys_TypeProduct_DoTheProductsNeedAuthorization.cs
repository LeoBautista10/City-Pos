namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Tb_sys_TypeProduct_DoTheProductsNeedAuthorization : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Sys_TypeProduct", "DoTheProductsNeedAuthorization", c => c.Boolean(nullable: false,defaultValue:false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Sys_TypeProduct", "DoTheProductsNeedAuthorization");
        }
    }
}
