namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_ValesCOments_maxlength : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Val_Vales", "Comments", c => c.String(maxLength: 300));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Val_Vales", "Comments", c => c.String());
        }
    }
}
