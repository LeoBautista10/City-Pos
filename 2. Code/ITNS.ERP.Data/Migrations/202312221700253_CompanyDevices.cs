namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CompanyDevices : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.Tb_Cat_Device", newName: "Tb_Cat_TypeDevices");
            AddColumn("dbo.Tb_Cat_CompanyDevices", "Serial", c => c.String(nullable: false, maxLength: 120));
            AddColumn("dbo.Tb_Cat_CompanyDevices", "Bk_BankId_FK", c => c.Int());
            AddColumn("dbo.Tb_Cat_CompanyDevices", "TypeDevicesId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Cat_CompanyDevices", "Bk_BankId_FK");
            CreateIndex("dbo.Tb_Cat_CompanyDevices", "TypeDevicesId_FK");
            AddForeignKey("dbo.Tb_Cat_CompanyDevices", "Bk_BankId_FK", "dbo.Tb_Bk_Bank", "Id");
            AddForeignKey("dbo.Tb_Cat_CompanyDevices", "TypeDevicesId_FK", "dbo.Tb_Cat_TypeDevices", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_CompanyDevices", "TypeDevicesId_FK", "dbo.Tb_Cat_TypeDevices");
            DropForeignKey("dbo.Tb_Cat_CompanyDevices", "Bk_BankId_FK", "dbo.Tb_Bk_Bank");
            DropIndex("dbo.Tb_Cat_CompanyDevices", new[] { "TypeDevicesId_FK" });
            DropIndex("dbo.Tb_Cat_CompanyDevices", new[] { "Bk_BankId_FK" });
            DropColumn("dbo.Tb_Cat_CompanyDevices", "TypeDevicesId_FK");
            DropColumn("dbo.Tb_Cat_CompanyDevices", "Bk_BankId_FK");
            DropColumn("dbo.Tb_Cat_CompanyDevices", "Serial");
            RenameTable(name: "dbo.Tb_Cat_TypeDevices", newName: "Tb_Cat_Device");
        }
    }
}
