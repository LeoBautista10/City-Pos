namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class TAL_column_length_Tb_CXCCXP_History : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Cat_Provider", "AccountToPaid_MXN", c => c.String(maxLength: 50));
            AlterColumn("dbo.Tb_Cat_Provider", "AccountToPaid_USD", c => c.String(maxLength: 50));
            AlterColumn("dbo.Tb_Cat_Provider", "AccountToPaid_EUR", c => c.String(maxLength: 50));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cat_Provider", "AccountToPaid_EUR", c => c.String(maxLength: 20));
            AlterColumn("dbo.Tb_Cat_Provider", "AccountToPaid_USD", c => c.String(maxLength: 20));
            AlterColumn("dbo.Tb_Cat_Provider", "AccountToPaid_MXN", c => c.String(maxLength: 20));
        }
    }
}
