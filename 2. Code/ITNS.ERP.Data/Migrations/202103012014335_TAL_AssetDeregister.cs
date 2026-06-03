namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class TAL_AssetDeregister : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Assets", "Invoice_Folio", c => c.String());
            AddColumn("dbo.Tb_Assets", "Deregister_Comment", c => c.String());
            AddColumn("dbo.Tb_Assets", "Deregister_Status", c => c.Int());
            AddColumn("dbo.Tb_Assets", "Deregister_UserAutoriceId_FK", c => c.Int());
            AddColumn("dbo.Tb_Assets", "Deregister_Autorice_Date", c => c.DateTime());
            AddColumn("dbo.Tb_Cat_AssetClassification", "Month", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_AssetClassification", "Month");
            DropColumn("dbo.Tb_Assets", "Deregister_Autorice_Date");
            DropColumn("dbo.Tb_Assets", "Deregister_UserAutoriceId_FK");
            DropColumn("dbo.Tb_Assets", "Deregister_Status");
            DropColumn("dbo.Tb_Assets", "Deregister_Comment");
            DropColumn("dbo.Tb_Assets", "Invoice_Folio");
        }
    }
}
