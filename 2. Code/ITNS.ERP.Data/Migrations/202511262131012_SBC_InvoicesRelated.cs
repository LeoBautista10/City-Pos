namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_InvoicesRelated : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.Tb_CFDI_InvoiceReplaces", newName: "Tb_CFDI_InvoiceInvoicesRelated");
            DropIndex("dbo.Tb_CFDI_InvoiceInvoicesRelated", new[] { "Id" });
            DropIndex("dbo.Tb_CFDI_InvoiceInvoicesRelated", new[] { "InvoiceId_OR" });
            DropIndex("dbo.Tb_CFDI_InvoiceInvoicesRelated", new[] { "InvoiceId_AP" });
            RenameColumn(table: "dbo.Tb_CFDI_InvoiceInvoicesRelated", name: "InvoiceId_AP", newName: "InvoiceId_AP_FK");
            RenameColumn(table: "dbo.Tb_CFDI_InvoiceInvoicesRelated", name: "InvoiceId_OR", newName: "InvoiceId_OR_FK");
            AddColumn("dbo.Tb_CFDI_InvoiceInvoicesRelated", "Sys_SAT_TypeRelationId_FK", c => c.Int(nullable: false));
            AlterColumn("dbo.Tb_CFDI_InvoiceInvoicesRelated", "InvoiceId_OR_FK", c => c.Int(nullable: false));
            AlterColumn("dbo.Tb_CFDI_InvoiceInvoicesRelated", "InvoiceId_AP_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_CFDI_InvoiceInvoicesRelated", new[] { "InvoiceId_OR_FK", "InvoiceId_AP_FK" }, unique: true);
            CreateIndex("dbo.Tb_CFDI_InvoiceInvoicesRelated", "Sys_SAT_TypeRelationId_FK");
            AddForeignKey("dbo.Tb_CFDI_InvoiceInvoicesRelated", "Sys_SAT_TypeRelationId_FK", "dbo.Tb_Sys_SAT_TypeRelation", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_CFDI_InvoiceInvoicesRelated", "Sys_SAT_TypeRelationId_FK", "dbo.Tb_Sys_SAT_TypeRelation");
            DropIndex("dbo.Tb_CFDI_InvoiceInvoicesRelated", new[] { "Sys_SAT_TypeRelationId_FK" });
            DropIndex("dbo.Tb_CFDI_InvoiceInvoicesRelated", new[] { "InvoiceId_OR_FK", "InvoiceId_AP_FK" });
            AlterColumn("dbo.Tb_CFDI_InvoiceInvoicesRelated", "InvoiceId_AP_FK", c => c.Int());
            AlterColumn("dbo.Tb_CFDI_InvoiceInvoicesRelated", "InvoiceId_OR_FK", c => c.Int());
            DropColumn("dbo.Tb_CFDI_InvoiceInvoicesRelated", "Sys_SAT_TypeRelationId_FK");
            RenameColumn(table: "dbo.Tb_CFDI_InvoiceInvoicesRelated", name: "InvoiceId_OR_FK", newName: "InvoiceId_OR");
            RenameColumn(table: "dbo.Tb_CFDI_InvoiceInvoicesRelated", name: "InvoiceId_AP_FK", newName: "InvoiceId_AP");
            CreateIndex("dbo.Tb_CFDI_InvoiceInvoicesRelated", "InvoiceId_AP");
            CreateIndex("dbo.Tb_CFDI_InvoiceInvoicesRelated", "InvoiceId_OR");
            CreateIndex("dbo.Tb_CFDI_InvoiceInvoicesRelated", "Id", unique: true);
            RenameTable(name: "dbo.Tb_CFDI_InvoiceInvoicesRelated", newName: "Tb_CFDI_InvoiceReplaces");
        }
    }
}
