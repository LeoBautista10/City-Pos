namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SC_Bank_remove_required : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_Bk_Bank", new[] { "Cat_CityId_FK" });
            AddColumn("dbo.Tb_Bk_Bank", "PettyCashManagerId_FK", c => c.Int());
            AlterColumn("dbo.Tb_Bk_Bank", "Name", c => c.String(maxLength: 120));
            AlterColumn("dbo.Tb_Bk_Bank", "BankBranch_Number", c => c.String(maxLength: 300));
            AlterColumn("dbo.Tb_Bk_Bank", "BankBranch_Name", c => c.String(maxLength: 300));
            AlterColumn("dbo.Tb_Bk_Bank", "Cat_CityId_FK", c => c.Int());
            AlterColumn("dbo.Tb_Bk_Bank", "Street", c => c.String(maxLength: 120));
            AlterColumn("dbo.Tb_Bk_Bank", "OutdoorNumber", c => c.String(maxLength: 10));
            AlterColumn("dbo.Tb_Bk_Bank", "Colony", c => c.String(maxLength: 120));
            AlterColumn("dbo.Tb_Bk_Bank", "PostalCode", c => c.String());
            AlterColumn("dbo.Tb_Bk_Bank", "Active", c => c.Boolean(nullable: false));
            CreateIndex("dbo.Tb_Bk_Bank", "Cat_CityId_FK");
            CreateIndex("dbo.Tb_Bk_Bank", "PettyCashManagerId_FK");
            AddForeignKey("dbo.Tb_Bk_Bank", "PettyCashManagerId_FK", "dbo.Tb_Admin_User", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Bk_Bank", "PettyCashManagerId_FK", "dbo.Tb_Admin_User");
            DropIndex("dbo.Tb_Bk_Bank", new[] { "PettyCashManagerId_FK" });
            DropIndex("dbo.Tb_Bk_Bank", new[] { "Cat_CityId_FK" });
            AlterColumn("dbo.Tb_Bk_Bank", "Active", c => c.Boolean());
            AlterColumn("dbo.Tb_Bk_Bank", "PostalCode", c => c.Int(nullable: false));
            AlterColumn("dbo.Tb_Bk_Bank", "Colony", c => c.String(nullable: false, maxLength: 120));
            AlterColumn("dbo.Tb_Bk_Bank", "OutdoorNumber", c => c.String(nullable: false, maxLength: 10));
            AlterColumn("dbo.Tb_Bk_Bank", "Street", c => c.String(nullable: false, maxLength: 120));
            AlterColumn("dbo.Tb_Bk_Bank", "Cat_CityId_FK", c => c.Int(nullable: false));
            AlterColumn("dbo.Tb_Bk_Bank", "BankBranch_Name", c => c.String(nullable: false, maxLength: 300));
            AlterColumn("dbo.Tb_Bk_Bank", "BankBranch_Number", c => c.String(nullable: false, maxLength: 300));
            AlterColumn("dbo.Tb_Bk_Bank", "Name", c => c.String(nullable: false, maxLength: 120));
            DropColumn("dbo.Tb_Bk_Bank", "PettyCashManagerId_FK");
            CreateIndex("dbo.Tb_Bk_Bank", "Cat_CityId_FK");
        }
    }
}
