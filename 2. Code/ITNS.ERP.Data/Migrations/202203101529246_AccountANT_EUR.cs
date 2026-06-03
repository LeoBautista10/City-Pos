namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AccountANT_EUR : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Provider", "Cat_AccountANTEURId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Cat_Provider", "Cat_AccountANTEURId_FK");
            AddForeignKey("dbo.Tb_Cat_Provider", "Cat_AccountANTEURId_FK", "dbo.Tb_Cat_Account", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_Provider", "Cat_AccountANTEURId_FK", "dbo.Tb_Cat_Account");
            DropIndex("dbo.Tb_Cat_Provider", new[] { "Cat_AccountANTEURId_FK" });
            DropColumn("dbo.Tb_Cat_Provider", "Cat_AccountANTEURId_FK");
        }
    }
}
