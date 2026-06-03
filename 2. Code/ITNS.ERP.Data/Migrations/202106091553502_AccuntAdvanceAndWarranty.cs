namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AccuntAdvanceAndWarranty : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Provider", "Cat_AccountANTId_FK", c => c.Int());
            AddColumn("dbo.Tb_Cat_Provider", "Cat_AccountWARId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Cat_Provider", "Cat_AccountANTId_FK");
            CreateIndex("dbo.Tb_Cat_Provider", "Cat_AccountWARId_FK");
            AddForeignKey("dbo.Tb_Cat_Provider", "Cat_AccountANTId_FK", "dbo.Tb_Cat_Account", "Id");
            AddForeignKey("dbo.Tb_Cat_Provider", "Cat_AccountWARId_FK", "dbo.Tb_Cat_Account", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_Provider", "Cat_AccountWARId_FK", "dbo.Tb_Cat_Account");
            DropForeignKey("dbo.Tb_Cat_Provider", "Cat_AccountANTId_FK", "dbo.Tb_Cat_Account");
            DropIndex("dbo.Tb_Cat_Provider", new[] { "Cat_AccountWARId_FK" });
            DropIndex("dbo.Tb_Cat_Provider", new[] { "Cat_AccountANTId_FK" });
            DropColumn("dbo.Tb_Cat_Provider", "Cat_AccountWARId_FK");
            DropColumn("dbo.Tb_Cat_Provider", "Cat_AccountANTId_FK");
        }
    }
}
