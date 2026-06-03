namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Delete_column_customer_shiptor_ridId : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.Tb_Cat_CustomerShipTo", "NumRegIdTrib");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_Cat_CustomerShipTo", "NumRegIdTrib", c => c.String(maxLength: 40));
        }
    }
}
