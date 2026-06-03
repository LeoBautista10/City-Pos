namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Add_Brands_FK_Buyers : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Brand", "BuyerId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Cat_Brand", "BuyerId_FK");
            AddForeignKey("dbo.Tb_Cat_Brand", "BuyerId_FK", "dbo.Tb_Cat_Buyers", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_Brand", "BuyerId_FK", "dbo.Tb_Cat_Buyers");
            DropIndex("dbo.Tb_Cat_Brand", new[] { "BuyerId_FK" });
            DropColumn("dbo.Tb_Cat_Brand", "BuyerId_FK");
        }
    }
}
