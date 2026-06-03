namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ProblemIMP_Logistic : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_LO_Logistic", "ProblemIMP", c => c.Boolean());
            AddColumn("dbo.Tb_LO_Logistic", "CommentProblemIMP", c => c.String(maxLength: 1000));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_LO_Logistic", "CommentProblemIMP");
            DropColumn("dbo.Tb_LO_Logistic", "ProblemIMP");
        }
    }
}
