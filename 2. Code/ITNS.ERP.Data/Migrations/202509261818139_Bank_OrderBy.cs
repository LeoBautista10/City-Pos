namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Bank_OrderBy : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Bk_Bank", "Orderby", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Bk_Bank", "Orderby");
        }
    }
}
