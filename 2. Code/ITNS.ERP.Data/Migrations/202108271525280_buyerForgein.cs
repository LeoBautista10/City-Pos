namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class buyerForgein : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_LO_Logistic", "Cat_BuyerId_FK", c => c.Int());
            AddColumn("dbo.Tb_Cat_Buyers", "Foreign", c => c.Boolean(nullable: false));
            CreateIndex("dbo.Tb_LO_Logistic", "Cat_BuyerId_FK");
            AddForeignKey("dbo.Tb_LO_Logistic", "Cat_BuyerId_FK", "dbo.Tb_Cat_Buyers", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_LO_Logistic", "Cat_BuyerId_FK", "dbo.Tb_Cat_Buyers");
            DropIndex("dbo.Tb_LO_Logistic", new[] { "Cat_BuyerId_FK" });
            DropColumn("dbo.Tb_Cat_Buyers", "Foreign");
            DropColumn("dbo.Tb_LO_Logistic", "Cat_BuyerId_FK");
        }
    }
}
