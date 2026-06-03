namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CommentInBranchExpense : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Kpi_BranchExpense", "Comment", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Kpi_BranchExpense", "Comment");
        }
    }
}
