namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AccountEx_Subgroup : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_SubGroup", "Cat_AccountExId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Cat_SubGroup", "Cat_AccountExId_FK");
            AddForeignKey("dbo.Tb_Cat_SubGroup", "Cat_AccountExId_FK", "dbo.Tb_Cat_Account", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_SubGroup", "Cat_AccountExId_FK", "dbo.Tb_Cat_Account");
            DropIndex("dbo.Tb_Cat_SubGroup", new[] { "Cat_AccountExId_FK" });
            DropColumn("dbo.Tb_Cat_SubGroup", "Cat_AccountExId_FK");
        }
    }
}
