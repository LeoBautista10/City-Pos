namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_deleteActive_SocioCOnvenio : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.Tb_Cre_SocioConvenios", "Active");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_Cre_SocioConvenios", "Active", c => c.Int(nullable: false));
        }
    }
}
