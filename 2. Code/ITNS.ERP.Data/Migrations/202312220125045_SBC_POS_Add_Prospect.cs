namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_POS_Add_Prospect : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_POS", "Cat_ProspectId_FK", c => c.Int());
            CreateIndex("dbo.Tb_SA_POS", "Cat_ProspectId_FK");
            AddForeignKey("dbo.Tb_SA_POS", "Cat_ProspectId_FK", "dbo.Tb_Cat_Customer", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_SA_POS", "Cat_ProspectId_FK", "dbo.Tb_Cat_Customer");
            DropIndex("dbo.Tb_SA_POS", new[] { "Cat_ProspectId_FK" });
            DropColumn("dbo.Tb_SA_POS", "Cat_ProspectId_FK");
        }
    }
}
