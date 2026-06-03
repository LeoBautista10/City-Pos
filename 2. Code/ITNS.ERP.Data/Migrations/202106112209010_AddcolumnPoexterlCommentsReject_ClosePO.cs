namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddcolumnPoexterlCommentsReject_ClosePO : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PO_PurchaseOrderExternal", "CommentsReject_ClosePO", c => c.String(maxLength: 300));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_PO_PurchaseOrderExternal", "CommentsReject_ClosePO");
        }
    }
}
