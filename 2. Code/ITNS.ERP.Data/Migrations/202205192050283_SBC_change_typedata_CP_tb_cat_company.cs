namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_change_typedata_CP_tb_cat_company : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Cat_Company", "PostalCode", c => c.String(nullable: false, maxLength: 10));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cat_Company", "PostalCode", c => c.Int(nullable: false));
        }
    }
}
