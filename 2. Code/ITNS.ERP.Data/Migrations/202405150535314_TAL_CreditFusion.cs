namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class TAL_CreditFusion : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.CreOrdenDePagoes", newName: "Tb_Cre_OrdenDePago");
            DropIndex("dbo.Tb_Cre_OrdenDePago", new[] { "Credito_Id" });
            DropColumn("dbo.Tb_Cre_OrdenDePago", "CreditoId_FK");
            RenameColumn(table: "dbo.Tb_Cre_OrdenDePago", name: "Credito_Id", newName: "CreditoId_FK");
            AddColumn("dbo.Tb_Cre_Credito", "MontoPreAutorizado", c => c.Double());
            AddColumn("dbo.Tb_Cre_Credito", "FehaVigenciaPre", c => c.DateTime());
            AddColumn("dbo.Tb_Cre_Credito", "stpClabe", c => c.String(maxLength: 20));
            AddColumn("dbo.Tb_Cre_Credito", "Estatus", c => c.Int(nullable: false));
            AddColumn("dbo.Tb_Cre_Referencias", "Calle", c => c.String());
            AddColumn("dbo.Tb_Cre_Referencias", "Colonia", c => c.String());
            AddColumn("dbo.Tb_Cre_Referencias", "NumeroExterior", c => c.String());
            AddColumn("dbo.Tb_Cre_Referencias", "NumeroInterior", c => c.String());
            AddColumn("dbo.Tb_Cre_Referencias", "CalleReferencia", c => c.String());
            AddColumn("dbo.Tb_Cre_Referencias", "CodigoPostal", c => c.String());
            AddColumn("dbo.Tb_Cre_Referencias", "Cat_CityId_FK", c => c.Int());
            AlterColumn("dbo.Tb_Cre_OrdenDePago", "NumeroOrden", c => c.String(maxLength: 100));
            AlterColumn("dbo.Tb_Cre_OrdenDePago", "Referencia", c => c.String(maxLength: 100));
            AlterColumn("dbo.Tb_Cre_OrdenDePago", "Monto", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AlterColumn("dbo.Tb_Cre_OrdenDePago", "CreditoId_FK", c => c.Int(nullable: false));
            AlterColumn("dbo.Tb_Cre_Referencias", "ApMaterno", c => c.String(nullable: false, maxLength: 500));
            CreateIndex("dbo.Tb_Cre_OrdenDePago", "CreditoId_FK");
            CreateIndex("dbo.Tb_Cre_Referencias", "Cat_CityId_FK");
            AddForeignKey("dbo.Tb_Cre_Referencias", "Cat_CityId_FK", "dbo.Tb_Cat_City", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_Referencias", "Cat_CityId_FK", "dbo.Tb_Cat_City");
            DropIndex("dbo.Tb_Cre_Referencias", new[] { "Cat_CityId_FK" });
            DropIndex("dbo.Tb_Cre_OrdenDePago", new[] { "CreditoId_FK" });
            AlterColumn("dbo.Tb_Cre_Referencias", "ApMaterno", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AlterColumn("dbo.Tb_Cre_OrdenDePago", "CreditoId_FK", c => c.Int());
            AlterColumn("dbo.Tb_Cre_OrdenDePago", "Monto", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AlterColumn("dbo.Tb_Cre_OrdenDePago", "Referencia", c => c.String());
            AlterColumn("dbo.Tb_Cre_OrdenDePago", "NumeroOrden", c => c.String());
            DropColumn("dbo.Tb_Cre_Referencias", "Cat_CityId_FK");
            DropColumn("dbo.Tb_Cre_Referencias", "CodigoPostal");
            DropColumn("dbo.Tb_Cre_Referencias", "CalleReferencia");
            DropColumn("dbo.Tb_Cre_Referencias", "NumeroInterior");
            DropColumn("dbo.Tb_Cre_Referencias", "NumeroExterior");
            DropColumn("dbo.Tb_Cre_Referencias", "Colonia");
            DropColumn("dbo.Tb_Cre_Referencias", "Calle");
            DropColumn("dbo.Tb_Cre_Credito", "Estatus");
            DropColumn("dbo.Tb_Cre_Credito", "stpClabe");
            DropColumn("dbo.Tb_Cre_Credito", "FehaVigenciaPre");
            DropColumn("dbo.Tb_Cre_Credito", "MontoPreAutorizado");
            RenameColumn(table: "dbo.Tb_Cre_OrdenDePago", name: "CreditoId_FK", newName: "Credito_Id");
            AddColumn("dbo.Tb_Cre_OrdenDePago", "CreditoId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_Cre_OrdenDePago", "Credito_Id");
            RenameTable(name: "dbo.Tb_Cre_OrdenDePago", newName: "CreOrdenDePagoes");
        }
    }
}
