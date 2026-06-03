namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_SecondFiscalAddress_Warehouse : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_WHS_Warehouse", "SecondFiscalAddress", c => c.Boolean(nullable: false, defaultValue:false));
            AddColumn("dbo.Tb_WHS_Warehouse", "Cat_FiscalAddressId_Fk", c => c.Int());
            CreateIndex("dbo.Tb_WHS_Warehouse", "Cat_FiscalAddressId_Fk");
            AddForeignKey("dbo.Tb_WHS_Warehouse", "Cat_FiscalAddressId_Fk", "dbo.Tb_Cat_FiscalAddress", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_WHS_Warehouse", "Cat_FiscalAddressId_Fk", "dbo.Tb_Cat_FiscalAddress");
            DropIndex("dbo.Tb_WHS_Warehouse", new[] { "Cat_FiscalAddressId_Fk" });
            DropColumn("dbo.Tb_WHS_Warehouse", "Cat_FiscalAddressId_Fk");
            DropColumn("dbo.Tb_WHS_Warehouse", "SecondFiscalAddress");
        }
    }
}
