namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Services_question_add_typeAnswer : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Questions", "TypeAnswer", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_Questions", "TypeAnswer");
        }
    }
}
