namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_customer_shipto_LENGTH : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Cat_CustomerShipTo", "ReferenceStreet", c => c.String());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cat_CustomerShipTo", "ReferenceStreet", c => c.String(maxLength: 300));
        }
    }
}
