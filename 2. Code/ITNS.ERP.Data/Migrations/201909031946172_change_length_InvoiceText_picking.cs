namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class change_length_InvoiceText_picking : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_PiL_PickingListItem", "InvoiceText", c => c.String(maxLength: 1000));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_PiL_PickingListItem", "InvoiceText", c => c.String(maxLength: 300));
        }
    }
}
