namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Tb_city_add_colum_sat_code : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_City", "SAT_Code", c => c.String(maxLength: 10));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_City", "SAT_Code");
        }
    }
}
