namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class PPinvoice_ExpensesAccount : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PP_Invoice", "Cat_AccountExpense_Id_FK", c => c.Int());
            CreateIndex("dbo.Tb_PP_Invoice", "Cat_AccountExpense_Id_FK");
            AddForeignKey("dbo.Tb_PP_Invoice", "Cat_AccountExpense_Id_FK", "dbo.Tb_Cat_Account", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PP_Invoice", "Cat_AccountExpense_Id_FK", "dbo.Tb_Cat_Account");
            DropIndex("dbo.Tb_PP_Invoice", new[] { "Cat_AccountExpense_Id_FK" });
            DropColumn("dbo.Tb_PP_Invoice", "Cat_AccountExpense_Id_FK");
        }
    }
}
