namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class BMH_Tb_Cat_CargoShip_added_code : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Cat_CargoShip", "Code", c => c.String(nullable: false, maxLength: 10));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cat_CargoShip", "Code", c => c.String());
        }
    }
}
