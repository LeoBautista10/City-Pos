namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Add_fields_AuthorizedtoClose : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PO_PurchaseOrderExternal", "IsAuthorizedToClose", c => c.Boolean(nullable: false, defaultValue:false));
            AddColumn("dbo.Tb_PO_PurchaseOrderExternal", "Date_AuthorizedToClose", c => c.DateTime());
            AddColumn("dbo.Tb_PO_PurchaseOrderExternal", "UserId_AuthorizedToClose", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_PO_PurchaseOrderExternal", "UserId_AuthorizedToClose");
            DropColumn("dbo.Tb_PO_PurchaseOrderExternal", "Date_AuthorizedToClose");
            DropColumn("dbo.Tb_PO_PurchaseOrderExternal", "IsAuthorizedToClose");
        }
    }
}
