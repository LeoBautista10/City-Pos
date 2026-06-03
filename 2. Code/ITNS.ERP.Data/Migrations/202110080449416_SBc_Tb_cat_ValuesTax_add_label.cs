namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBc_Tb_cat_ValuesTax_add_label : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_ValueTaxes", "Label", c => c.String(maxLength: 120));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_ValueTaxes", "Label");
        }
    }
}
