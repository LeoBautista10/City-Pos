namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Logistic_in_Wharehouse : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_WHS_Warehouse", "Logistic", c => c.Boolean());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_WHS_Warehouse", "Logistic");
        }
    }
}
