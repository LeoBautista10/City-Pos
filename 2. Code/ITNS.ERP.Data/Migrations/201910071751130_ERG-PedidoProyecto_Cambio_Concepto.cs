namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ERGPedidoProyecto_Cambio_Concepto : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.Tb_SA_Sale_ProjectGroupItem", newName: "Tb_SA_Sale_ProjectConceptItem");
            RenameTable(name: "dbo.Tb_SA_Sale_ProjectGroup", newName: "Tb_SA_Sale_ProjectConcept");
            RenameColumn(table: "dbo.Tb_SA_Sale_ProjectConceptItem", name: "SA_ProjectGroupId_FK", newName: "SA_ProjectConcepId_FK");
            RenameIndex(table: "dbo.Tb_SA_Sale_ProjectConceptItem", name: "IX_SA_ProjectGroupId_FK", newName: "IX_SA_ProjectConcepId_FK");
            AddColumn("dbo.Tb_SA_Sale", "ResponsibleClient", c => c.String(maxLength: 120));
            AddColumn("dbo.Tb_SA_Sale_ProjectConcept", "Index", c => c.Int(nullable: false));
            AddColumn("dbo.Tb_SA_Sale_ProjectConcept", "Name", c => c.String(nullable: false, maxLength: 120));
            AddColumn("dbo.Tb_SA_Sale_ProjectConcept", "Description", c => c.String(nullable: false, maxLength: 600));
            DropColumn("dbo.Tb_SA_Sale_ProjectConcept", "Group");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_SA_Sale_ProjectConcept", "Group", c => c.String(nullable: false, maxLength: 120));
            DropColumn("dbo.Tb_SA_Sale_ProjectConcept", "Description");
            DropColumn("dbo.Tb_SA_Sale_ProjectConcept", "Name");
            DropColumn("dbo.Tb_SA_Sale_ProjectConcept", "Index");
            DropColumn("dbo.Tb_SA_Sale", "ResponsibleClient");
            RenameIndex(table: "dbo.Tb_SA_Sale_ProjectConceptItem", name: "IX_SA_ProjectConcepId_FK", newName: "IX_SA_ProjectGroupId_FK");
            RenameColumn(table: "dbo.Tb_SA_Sale_ProjectConceptItem", name: "SA_ProjectConcepId_FK", newName: "SA_ProjectGroupId_FK");
            RenameTable(name: "dbo.Tb_SA_Sale_ProjectConcept", newName: "Tb_SA_Sale_ProjectGroup");
            RenameTable(name: "dbo.Tb_SA_Sale_ProjectConceptItem", newName: "Tb_SA_Sale_ProjectGroupItem");
        }
    }
}
