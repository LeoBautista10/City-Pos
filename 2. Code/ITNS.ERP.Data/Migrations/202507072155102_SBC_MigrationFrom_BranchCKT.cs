namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_MigrationFrom_BranchCKT : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_POS", "CKT_ProspectadorId_Fk", c => c.Int());
            CreateIndex("dbo.Tb_SA_POS", "CKT_ProspectadorId_Fk");
            AddForeignKey("dbo.Tb_SA_POS", "CKT_ProspectadorId_Fk", "dbo.Tb_Admin_User", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_SA_POS", "CKT_ProspectadorId_Fk", "dbo.Tb_Admin_User");
            DropIndex("dbo.Tb_SA_POS", new[] { "CKT_ProspectadorId_Fk" });
            DropColumn("dbo.Tb_SA_POS", "CKT_ProspectadorId_Fk");
        }
    }
}
