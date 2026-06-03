namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ERGTrasfe_Masiva_Status : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Sys_MassTransferStatus",
                c => new
                    {
                        Id = c.Int(nullable: false),
                        Name = c.String(nullable: false, maxLength: 120),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            AddColumn("dbo.Tb_PiL_PickingList", "ProjectSale_Observations", c => c.String(maxLength: 1000));
            AddColumn("dbo.Tb_Tran_MassTransfer", "Sys_MassTransferStatusId_FK", c => c.Int(nullable: false));
            AlterColumn("dbo.Tb_SA_Sale_ProjectConceptItem", "Name", c => c.String(nullable: false, maxLength: 1500));
            AlterColumn("dbo.Tb_SA_Sale_ProjectConcept", "Description", c => c.String(maxLength: 600));
            CreateIndex("dbo.Tb_Tran_MassTransfer", "Sys_MassTransferStatusId_FK");
            AddForeignKey("dbo.Tb_Tran_MassTransfer", "Sys_MassTransferStatusId_FK", "dbo.Tb_Sys_MassTransferStatus", "Id");
            DropColumn("dbo.Tb_Tran_MassTransfer", "Status");
            DropColumn("dbo.Tb_Tran_MassTransfer", "WithDifferences");
            DropColumn("dbo.Tb_Tran_MassTransfer", "Adjusted");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_Tran_MassTransfer", "Adjusted", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_Tran_MassTransfer", "WithDifferences", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_Tran_MassTransfer", "Status", c => c.Boolean(nullable: false));
            DropForeignKey("dbo.Tb_Tran_MassTransfer", "Sys_MassTransferStatusId_FK", "dbo.Tb_Sys_MassTransferStatus");
            DropIndex("dbo.Tb_Tran_MassTransfer", new[] { "Sys_MassTransferStatusId_FK" });
            AlterColumn("dbo.Tb_SA_Sale_ProjectConcept", "Description", c => c.String(nullable: false, maxLength: 600));
            AlterColumn("dbo.Tb_SA_Sale_ProjectConceptItem", "Name", c => c.String(nullable: false, maxLength: 600));
            DropColumn("dbo.Tb_Tran_MassTransfer", "Sys_MassTransferStatusId_FK");
            DropColumn("dbo.Tb_PiL_PickingList", "ProjectSale_Observations");
            DropTable("dbo.Tb_Sys_MassTransferStatus");
        }
    }
}
