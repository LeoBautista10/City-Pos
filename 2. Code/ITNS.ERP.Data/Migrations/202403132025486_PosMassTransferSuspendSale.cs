namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class PosMassTransferSuspendSale : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Customer", "SuspendedOVRequerid", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_Cat_CompanyConfigPOS", "MassTransferRepositionDay", c => c.Int(nullable: false));
            AddColumn("dbo.Tb_Cat_CompanyConfigPOS", "MassTransferSaleDay", c => c.Int(nullable: false));
            AddColumn("dbo.Tb_Cat_CompanyConfigPOS", "MassTransferJsonGroupId", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CompanyConfigPOS", "MassTransferJsonGroupId");
            DropColumn("dbo.Tb_Cat_CompanyConfigPOS", "MassTransferSaleDay");
            DropColumn("dbo.Tb_Cat_CompanyConfigPOS", "MassTransferRepositionDay");
            DropColumn("dbo.Tb_Cat_Customer", "SuspendedOVRequerid");
        }
    }
}
