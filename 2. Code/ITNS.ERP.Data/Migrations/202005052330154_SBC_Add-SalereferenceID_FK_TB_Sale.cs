namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_AddSalereferenceID_FK_TB_Sale : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_Sale", "SaleReference", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_SA_Sale", "SaleReferenceId_FK", c => c.Int());
            CreateIndex("dbo.Tb_SA_Sale", "SaleReferenceId_FK");
            AddForeignKey("dbo.Tb_SA_Sale", "SaleReferenceId_FK", "dbo.Tb_SA_Sale", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_SA_Sale", "SaleReferenceId_FK", "dbo.Tb_SA_Sale");
            DropIndex("dbo.Tb_SA_Sale", new[] { "SaleReferenceId_FK" });
            DropColumn("dbo.Tb_SA_Sale", "SaleReferenceId_FK");
            DropColumn("dbo.Tb_SA_Sale", "SaleReference");
        }
    }
}
