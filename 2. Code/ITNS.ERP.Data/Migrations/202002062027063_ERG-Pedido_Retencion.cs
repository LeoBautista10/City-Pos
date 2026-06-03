namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ERGPedido_Retencion : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_Sale", "Retention", c => c.Boolean());
            AddColumn("dbo.Tb_SA_Sale", "Cat_ValueTaxesId_FK", c => c.Int());
            AddColumn("dbo.Tb_SA_Sale", "RetentionRate", c => c.Decimal(precision: 18, scale: 6));
            CreateIndex("dbo.Tb_SA_Sale", "Cat_ValueTaxesId_FK");
            AddForeignKey("dbo.Tb_SA_Sale", "Cat_ValueTaxesId_FK", "dbo.Tb_Cat_ValueTaxes", "Id");
            DropColumn("dbo.Tb_SA_Sale", "Service");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_SA_Sale", "Service", c => c.Boolean());
            DropForeignKey("dbo.Tb_SA_Sale", "Cat_ValueTaxesId_FK", "dbo.Tb_Cat_ValueTaxes");
            DropIndex("dbo.Tb_SA_Sale", new[] { "Cat_ValueTaxesId_FK" });
            DropColumn("dbo.Tb_SA_Sale", "RetentionRate");
            DropColumn("dbo.Tb_SA_Sale", "Cat_ValueTaxesId_FK");
            DropColumn("dbo.Tb_SA_Sale", "Retention");
        }
    }
}
