namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class TAL_TypeLogistic_in_Table_Logistic : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_LO_Logistic", "Cat_TypeLogisticId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_LO_Logistic", "Cat_TypeLogisticId_FK");
            AddForeignKey("dbo.Tb_LO_Logistic", "Cat_TypeLogisticId_FK", "dbo.Tb_Sys_ TypeLogistic", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_LO_Logistic", "Cat_TypeLogisticId_FK", "dbo.Tb_Sys_ TypeLogistic");
            DropIndex("dbo.Tb_LO_Logistic", new[] { "Cat_TypeLogisticId_FK" });
            DropColumn("dbo.Tb_LO_Logistic", "Cat_TypeLogisticId_FK");
        }
    }
}
