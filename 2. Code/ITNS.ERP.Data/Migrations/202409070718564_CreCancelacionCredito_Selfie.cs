namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CreCancelacionCredito_Selfie : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_CancelacionCredito", "Selfie", c => c.String(maxLength: 500));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cre_CancelacionCredito", "Selfie");
        }
    }
}
