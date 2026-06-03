namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Contract_Series : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Tb_Sv_Contract_File", "ContractId_FK", "dbo.Tb_Sv_Contract");
            DropForeignKey("dbo.Tb_Sv_Contract", "WarehouseLotItemId_FK", "dbo.Tb_WHS_Warehouse_LotItem");
            DropIndex("dbo.Tb_Sv_Contract", new[] { "WarehouseLotItemId_FK" });
            DropIndex("dbo.Tb_Sv_Contract_File", new[] { "ContractId_FK" });
            CreateTable(
                "dbo.Contract_Series",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ContractIf_Fk = c.Int(nullable: false),
                        WarehouseLotItemId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                        Contract_Id = c.Int(),
                        Warehouse_LotItem_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Sv_Contract", t => t.Contract_Id)
                .ForeignKey("dbo.Tb_WHS_Warehouse_LotItem", t => t.Warehouse_LotItem_Id)
                .Index(t => t.Contract_Id)
                .Index(t => t.Warehouse_LotItem_Id);
            
            AddColumn("dbo.Tb_Sv_Contract_File", "Contract_SeriesiD_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_Sv_Contract_File", "Contract_SeriesiD_FK");
            AddForeignKey("dbo.Tb_Sv_Contract_File", "Contract_SeriesiD_FK", "dbo.Contract_Series", "Id");
            DropColumn("dbo.Tb_Sv_Contract", "WarehouseLotItemId_FK");
            DropColumn("dbo.Tb_Sv_Contract_File", "ContractId_FK");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_Sv_Contract_File", "ContractId_FK", c => c.Int(nullable: false));
            AddColumn("dbo.Tb_Sv_Contract", "WarehouseLotItemId_FK", c => c.Int(nullable: false));
            DropForeignKey("dbo.Contract_Series", "Warehouse_LotItem_Id", "dbo.Tb_WHS_Warehouse_LotItem");
            DropForeignKey("dbo.Tb_Sv_Contract_File", "Contract_SeriesiD_FK", "dbo.Contract_Series");
            DropForeignKey("dbo.Contract_Series", "Contract_Id", "dbo.Tb_Sv_Contract");
            DropIndex("dbo.Tb_Sv_Contract_File", new[] { "Contract_SeriesiD_FK" });
            DropIndex("dbo.Contract_Series", new[] { "Warehouse_LotItem_Id" });
            DropIndex("dbo.Contract_Series", new[] { "Contract_Id" });
            DropColumn("dbo.Tb_Sv_Contract_File", "Contract_SeriesiD_FK");
            DropTable("dbo.Contract_Series");
            CreateIndex("dbo.Tb_Sv_Contract_File", "ContractId_FK");
            CreateIndex("dbo.Tb_Sv_Contract", "WarehouseLotItemId_FK");
            AddForeignKey("dbo.Tb_Sv_Contract", "WarehouseLotItemId_FK", "dbo.Tb_WHS_Warehouse_LotItem", "Id");
            AddForeignKey("dbo.Tb_Sv_Contract_File", "ContractId_FK", "dbo.Tb_Sv_Contract", "Id");
        }
    }
}
