namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_TB_EOrder_Add_column_IsItPaidInCash : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_RE_ReceptionItemItems", "IsItPaidInCash", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_RE_ReceptionItemItems", "IsItPaidInCash");
        }
    }
}
