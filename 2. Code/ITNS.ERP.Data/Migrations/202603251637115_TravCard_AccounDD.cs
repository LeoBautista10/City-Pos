namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class TravCard_AccounDD : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Trav_Card", "Cat_AccountDDId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Trav_Card", "Cat_AccountDDId_FK");
            AddForeignKey("dbo.Tb_Trav_Card", "Cat_AccountDDId_FK", "dbo.Tb_Cat_Account", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Trav_Card", "Cat_AccountDDId_FK", "dbo.Tb_Cat_Account");
            DropIndex("dbo.Tb_Trav_Card", new[] { "Cat_AccountDDId_FK" });
            DropColumn("dbo.Tb_Trav_Card", "Cat_AccountDDId_FK");
        }
    }
}
