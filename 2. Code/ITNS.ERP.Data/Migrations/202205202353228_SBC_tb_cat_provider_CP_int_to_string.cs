namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_tb_cat_provider_CP_int_to_string : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Cat_Provider", "PostalCode", c => c.String(nullable: false, maxLength: 10));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cat_Provider", "PostalCode", c => c.Int(nullable: false));
        }
    }
}
