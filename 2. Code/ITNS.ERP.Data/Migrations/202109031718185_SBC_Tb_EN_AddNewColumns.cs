namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Tb_EN_AddNewColumns : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_ExitNoteItem", "WeighingMachineId_FK", c => c.Int());
            AddColumn("dbo.Tb_SA_ExitNoteItem", "Comments", c => c.String(maxLength: 500));
            AddColumn("dbo.Tb_RE_ReceptionItemItems", "WeighingMachineId_FK", c => c.Int());
            CreateIndex("dbo.Tb_SA_ExitNoteItem", "WeighingMachineId_FK");
            CreateIndex("dbo.Tb_RE_ReceptionItemItems", "WeighingMachineId_FK");
            AddForeignKey("dbo.Tb_RE_ReceptionItemItems", "WeighingMachineId_FK", "dbo.Tb_Cat_CompanyDevices", "Id");
            AddForeignKey("dbo.Tb_SA_ExitNoteItem", "WeighingMachineId_FK", "dbo.Tb_Cat_CompanyDevices", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_SA_ExitNoteItem", "WeighingMachineId_FK", "dbo.Tb_Cat_CompanyDevices");
            DropForeignKey("dbo.Tb_RE_ReceptionItemItems", "WeighingMachineId_FK", "dbo.Tb_Cat_CompanyDevices");
            DropIndex("dbo.Tb_RE_ReceptionItemItems", new[] { "WeighingMachineId_FK" });
            DropIndex("dbo.Tb_SA_ExitNoteItem", new[] { "WeighingMachineId_FK" });
            DropColumn("dbo.Tb_RE_ReceptionItemItems", "WeighingMachineId_FK");
            DropColumn("dbo.Tb_SA_ExitNoteItem", "Comments");
            DropColumn("dbo.Tb_SA_ExitNoteItem", "WeighingMachineId_FK");
        }
    }
}
