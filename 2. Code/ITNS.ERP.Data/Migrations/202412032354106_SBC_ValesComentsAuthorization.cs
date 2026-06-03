namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_ValesComentsAuthorization : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Val_Vales", "CommentsAuthoprization", c => c.String(maxLength: 600));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Val_Vales", "CommentsAuthoprization");
        }
    }
}
