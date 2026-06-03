namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Sale_Add_Reference : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_Sale", "Reference", c => c.String(maxLength: 200));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_SA_Sale", "Reference");
        }
    }
}
