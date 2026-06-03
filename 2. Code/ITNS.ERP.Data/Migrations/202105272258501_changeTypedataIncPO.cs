namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class changeTypedataIncPO : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_PO_PurchaseOrderExternal", "INC_PO", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_PO_PurchaseOrderExternal", "INC_PO", c => c.Int(nullable: false));
        }
    }
}
