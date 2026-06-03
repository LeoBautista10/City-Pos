namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_VasleApplyTo : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Val_Vales", "ApplyTo", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Val_Vales", "ApplyTo", c => c.Int());
        }
    }
}
