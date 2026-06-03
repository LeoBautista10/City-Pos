namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class TALPPInvoice_TotalProduct_UM : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PP_Invoice", "Cat_UnitOfMeasureID_FK", c => c.Int());
            AddColumn("dbo.Tb_PP_Invoice", "TotalProduct", c => c.Decimal(precision: 18, scale: 6));
            CreateIndex("dbo.Tb_PP_Invoice", "Cat_UnitOfMeasureID_FK");
            AddForeignKey("dbo.Tb_PP_Invoice", "Cat_UnitOfMeasureID_FK", "dbo.Tb_Cat_UnitOfMeasure", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PP_Invoice", "Cat_UnitOfMeasureID_FK", "dbo.Tb_Cat_UnitOfMeasure");
            DropIndex("dbo.Tb_PP_Invoice", new[] { "Cat_UnitOfMeasureID_FK" });
            DropColumn("dbo.Tb_PP_Invoice", "TotalProduct");
            DropColumn("dbo.Tb_PP_Invoice", "Cat_UnitOfMeasureID_FK");
        }
    }
}
