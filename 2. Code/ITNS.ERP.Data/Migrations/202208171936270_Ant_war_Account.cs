namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Ant_war_Account : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Provider", "Cat_AccountANTUSAId_FK", c => c.Int());
            AddColumn("dbo.Tb_Cat_Provider", "Cat_AccountWARUSAId_FK", c => c.Int());
            AddColumn("dbo.Tb_Cat_Provider", "Cat_AccountWAREURId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Cat_Provider", "Cat_AccountANTUSAId_FK");
            CreateIndex("dbo.Tb_Cat_Provider", "Cat_AccountWARUSAId_FK");
            CreateIndex("dbo.Tb_Cat_Provider", "Cat_AccountWAREURId_FK");
            AddForeignKey("dbo.Tb_Cat_Provider", "Cat_AccountANTUSAId_FK", "dbo.Tb_Cat_Account", "Id");
            AddForeignKey("dbo.Tb_Cat_Provider", "Cat_AccountWAREURId_FK", "dbo.Tb_Cat_Account", "Id");
            AddForeignKey("dbo.Tb_Cat_Provider", "Cat_AccountWARUSAId_FK", "dbo.Tb_Cat_Account", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_Provider", "Cat_AccountWARUSAId_FK", "dbo.Tb_Cat_Account");
            DropForeignKey("dbo.Tb_Cat_Provider", "Cat_AccountWAREURId_FK", "dbo.Tb_Cat_Account");
            DropForeignKey("dbo.Tb_Cat_Provider", "Cat_AccountANTUSAId_FK", "dbo.Tb_Cat_Account");
            DropIndex("dbo.Tb_Cat_Provider", new[] { "Cat_AccountWAREURId_FK" });
            DropIndex("dbo.Tb_Cat_Provider", new[] { "Cat_AccountWARUSAId_FK" });
            DropIndex("dbo.Tb_Cat_Provider", new[] { "Cat_AccountANTUSAId_FK" });
            DropColumn("dbo.Tb_Cat_Provider", "Cat_AccountWAREURId_FK");
            DropColumn("dbo.Tb_Cat_Provider", "Cat_AccountWARUSAId_FK");
            DropColumn("dbo.Tb_Cat_Provider", "Cat_AccountANTUSAId_FK");
        }
    }
}
