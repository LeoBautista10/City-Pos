namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class sbc_bancks_add_column_PettyCash : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Bk_Bank", "Is_PettyCash", c => c.Boolean(nullable: false, defaultValue:false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Bk_Bank", "Is_PettyCash");
        }
    }
}
