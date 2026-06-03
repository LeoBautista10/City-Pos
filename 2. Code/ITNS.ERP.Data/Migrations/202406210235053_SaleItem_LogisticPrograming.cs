namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SaleItem_LogisticPrograming : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Tb_SA_LogisticOVProgram", "SA_SaleId_FK", "dbo.Tb_SA_Sale");
            DropIndex("dbo.Tb_SA_LogisticOVProgram", new[] { "SA_SaleId_FK" });
            AddColumn("dbo.Tb_SA_LogisticOVProgram", "SA_SaleItemId_FK", c => c.Int(nullable: false));
            AddColumn("dbo.Tb_SA_LogisticOVProgram", "Week", c => c.Int());
            AddColumn("dbo.Tb_SA_LogisticOVProgram", "NoCita", c => c.String());
            AddColumn("dbo.Tb_SA_LogisticOVProgram", "BoxSend", c => c.Decimal(precision: 18, scale: 6));
            AddColumn("dbo.Tb_SA_LogisticOVProgram", "KgSend", c => c.Decimal(precision: 18, scale: 6));
            AddColumn("dbo.Tb_SA_LogisticOVProgram", "KgForBox", c => c.Decimal(precision: 18, scale: 6));
            AddColumn("dbo.Tb_SA_LogisticOVProgram", "BoxRecibed", c => c.Decimal(precision: 18, scale: 6));
            AddColumn("dbo.Tb_SA_LogisticOVProgram", "KgRecibed", c => c.Decimal(precision: 18, scale: 6));
            AddColumn("dbo.Tb_SA_LogisticOVProgram", "Label", c => c.String());
            CreateIndex("dbo.Tb_SA_LogisticOVProgram", "SA_SaleItemId_FK");
            AddForeignKey("dbo.Tb_SA_LogisticOVProgram", "SA_SaleItemId_FK", "dbo.Tb_SA_SaleItem", "Id");
            DropColumn("dbo.Tb_SA_LogisticOVProgram", "SA_SaleId_FK");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_SA_LogisticOVProgram", "SA_SaleId_FK", c => c.Int(nullable: false));
            DropForeignKey("dbo.Tb_SA_LogisticOVProgram", "SA_SaleItemId_FK", "dbo.Tb_SA_SaleItem");
            DropIndex("dbo.Tb_SA_LogisticOVProgram", new[] { "SA_SaleItemId_FK" });
            DropColumn("dbo.Tb_SA_LogisticOVProgram", "Label");
            DropColumn("dbo.Tb_SA_LogisticOVProgram", "KgRecibed");
            DropColumn("dbo.Tb_SA_LogisticOVProgram", "BoxRecibed");
            DropColumn("dbo.Tb_SA_LogisticOVProgram", "KgForBox");
            DropColumn("dbo.Tb_SA_LogisticOVProgram", "KgSend");
            DropColumn("dbo.Tb_SA_LogisticOVProgram", "BoxSend");
            DropColumn("dbo.Tb_SA_LogisticOVProgram", "NoCita");
            DropColumn("dbo.Tb_SA_LogisticOVProgram", "Week");
            DropColumn("dbo.Tb_SA_LogisticOVProgram", "SA_SaleItemId_FK");
            CreateIndex("dbo.Tb_SA_LogisticOVProgram", "SA_SaleId_FK");
            AddForeignKey("dbo.Tb_SA_LogisticOVProgram", "SA_SaleId_FK", "dbo.Tb_SA_Sale", "Id");
        }
    }
}
