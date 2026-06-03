namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MDRAddColumn_AccountUSD_Customer : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Customer", "Cat_AccountUSD_Id_FK", c => c.Int());
            CreateIndex("dbo.Tb_Cat_Customer", "Cat_AccountUSD_Id_FK");
            AddForeignKey("dbo.Tb_Cat_Customer", "Cat_AccountUSD_Id_FK", "dbo.Tb_Cat_Account", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_Customer", "Cat_AccountUSD_Id_FK", "dbo.Tb_Cat_Account");
            DropIndex("dbo.Tb_Cat_Customer", new[] { "Cat_AccountUSD_Id_FK" });
            DropColumn("dbo.Tb_Cat_Customer", "Cat_AccountUSD_Id_FK");
        }
    }
}
