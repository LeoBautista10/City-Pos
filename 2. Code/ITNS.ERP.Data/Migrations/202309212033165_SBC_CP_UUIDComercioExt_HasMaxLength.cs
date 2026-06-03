namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_CP_UUIDComercioExt_HasMaxLength : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_CFDI_InvoiceTransferInformation_Goods", "UUIDComercioExt", c => c.String(maxLength: 40));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_CFDI_InvoiceTransferInformation_Goods", "UUIDComercioExt", c => c.String(maxLength: 15));
        }
    }
}
