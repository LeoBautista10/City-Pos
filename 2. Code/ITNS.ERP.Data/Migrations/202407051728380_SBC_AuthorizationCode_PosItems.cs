namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_AuthorizationCode_PosItems : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_POSItems", "AuthorizationCode", c => c.String(maxLength: 120));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_SA_POSItems", "AuthorizationCode");
        }
    }
}
