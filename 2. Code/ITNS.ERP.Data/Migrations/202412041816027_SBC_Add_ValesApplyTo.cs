namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Add_ValesApplyTo : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Val_Vales", "ApplyTo", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Val_Vales", "ApplyTo");
        }
    }
}
