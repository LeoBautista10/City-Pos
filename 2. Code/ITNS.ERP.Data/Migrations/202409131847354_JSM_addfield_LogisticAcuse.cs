namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_addfield_LogisticAcuse : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_LogisticAcuse", "Folio", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_SA_LogisticAcuse", "Folio");
        }
    }
}
