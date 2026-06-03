namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_groupPercentages_1_1 : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_Cat_RetailDownPaymentPercentages", new[] { "Cat_GroupId_FK" });
            DropPrimaryKey("dbo.Tb_Cat_RetailDownPaymentPercentages");
            AddPrimaryKey("dbo.Tb_Cat_RetailDownPaymentPercentages", "Cat_GroupId_FK");
            CreateIndex("dbo.Tb_Cat_RetailDownPaymentPercentages", "Cat_GroupId_FK");
            DropColumn("dbo.Tb_Cat_RetailDownPaymentPercentages", "Id");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_Cat_RetailDownPaymentPercentages", "Id", c => c.Int(nullable: false, identity: true));
            DropIndex("dbo.Tb_Cat_RetailDownPaymentPercentages", new[] { "Cat_GroupId_FK" });
            DropPrimaryKey("dbo.Tb_Cat_RetailDownPaymentPercentages");
            AddPrimaryKey("dbo.Tb_Cat_RetailDownPaymentPercentages", "Id");
            CreateIndex("dbo.Tb_Cat_RetailDownPaymentPercentages", "Cat_GroupId_FK", unique: true);
        }
    }
}
