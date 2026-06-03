namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MDRAddField_SpecialRequirements_SampleEngineer : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Sam_SampleApplication_Engineer", "SpecialRequirements", c => c.String(maxLength: 250));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Sam_SampleApplication_Engineer", "SpecialRequirements");
        }
    }
}
