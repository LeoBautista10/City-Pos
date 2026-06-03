namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_TB_Cat_sellercenter_add_column_LastSynchronization : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_SellerCenters", "LastSynchronization", c => c.DateTime());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_SellerCenters", "LastSynchronization");
        }
    }
}
