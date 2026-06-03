namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_add_Conext_Series : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.Contract_Series", newName: "Tb_Sv_Contract_Series");
            DropIndex("dbo.Tb_Sv_Contract_Series", new[] { "Contract_Id" });
            DropIndex("dbo.Tb_Sv_Contract_Series", new[] { "Warehouse_LotItem_Id" });
            DropColumn("dbo.Tb_Sv_Contract_Series", "WarehouseLotItemId_FK");
            DropColumn("dbo.Tb_Sv_Contract_Series", "ContractIf_Fk");
            RenameColumn(table: "dbo.Tb_Sv_Contract_Series", name: "Warehouse_LotItem_Id", newName: "WarehouseLotItemId_FK");
            RenameColumn(table: "dbo.Tb_Sv_Contract_Series", name: "Contract_Id", newName: "ContractIf_Fk");
            AlterColumn("dbo.Tb_Sv_Contract_Series", "ContractIf_Fk", c => c.Int(nullable: false));
            AlterColumn("dbo.Tb_Sv_Contract_Series", "WarehouseLotItemId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_Sv_Contract_Series", "ContractIf_Fk");
            CreateIndex("dbo.Tb_Sv_Contract_Series", "WarehouseLotItemId_FK");
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_Sv_Contract_Series", new[] { "WarehouseLotItemId_FK" });
            DropIndex("dbo.Tb_Sv_Contract_Series", new[] { "ContractIf_Fk" });
            AlterColumn("dbo.Tb_Sv_Contract_Series", "WarehouseLotItemId_FK", c => c.Int());
            AlterColumn("dbo.Tb_Sv_Contract_Series", "ContractIf_Fk", c => c.Int());
            RenameColumn(table: "dbo.Tb_Sv_Contract_Series", name: "ContractIf_Fk", newName: "Contract_Id");
            RenameColumn(table: "dbo.Tb_Sv_Contract_Series", name: "WarehouseLotItemId_FK", newName: "Warehouse_LotItem_Id");
            AddColumn("dbo.Tb_Sv_Contract_Series", "ContractIf_Fk", c => c.Int(nullable: false));
            AddColumn("dbo.Tb_Sv_Contract_Series", "WarehouseLotItemId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_Sv_Contract_Series", "Warehouse_LotItem_Id");
            CreateIndex("dbo.Tb_Sv_Contract_Series", "Contract_Id");
            RenameTable(name: "dbo.Tb_Sv_Contract_Series", newName: "Contract_Series");
        }
    }
}
