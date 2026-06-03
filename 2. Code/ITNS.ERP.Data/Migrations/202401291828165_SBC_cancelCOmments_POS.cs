namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_cancelCOmments_POS : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_POS", "CommentsCancelation", c => c.String(maxLength: 250));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_SA_POS", "CommentsCancelation");
        }
    }
}
