namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_CHANGETYPEDATO_LOGGROUP : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Ecommerce_GroupLog", "NameActual", c => c.String(maxLength: 120));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Ecommerce_GroupLog", "NameActual", c => c.Int(nullable: false));
        }
    }
}
