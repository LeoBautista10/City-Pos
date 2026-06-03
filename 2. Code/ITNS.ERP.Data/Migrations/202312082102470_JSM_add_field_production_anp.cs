namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_add_field_production_anp : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_ANP_ApprovalNewProducts_Production", "Observation", c => c.String(maxLength: 300));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_ANP_ApprovalNewProducts_Production", "Observation");
        }
    }
}
