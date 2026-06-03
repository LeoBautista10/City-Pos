namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class TAL_Trav_ExpensesAccount : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Trav_Card", "Cat_AccountNDId_FK", c => c.Int());
            AddColumn("dbo.Tb_Trav_TypeExpense", "Cat_AccountNDId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Trav_Card", "Cat_AccountNDId_FK");
            CreateIndex("dbo.Tb_Trav_TypeExpense", "Cat_AccountNDId_FK");
            AddForeignKey("dbo.Tb_Trav_Card", "Cat_AccountNDId_FK", "dbo.Tb_Cat_Account", "Id");
            AddForeignKey("dbo.Tb_Trav_TypeExpense", "Cat_AccountNDId_FK", "dbo.Tb_Cat_Account", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Trav_TypeExpense", "Cat_AccountNDId_FK", "dbo.Tb_Cat_Account");
            DropForeignKey("dbo.Tb_Trav_Card", "Cat_AccountNDId_FK", "dbo.Tb_Cat_Account");
            DropIndex("dbo.Tb_Trav_TypeExpense", new[] { "Cat_AccountNDId_FK" });
            DropIndex("dbo.Tb_Trav_Card", new[] { "Cat_AccountNDId_FK" });
            DropColumn("dbo.Tb_Trav_TypeExpense", "Cat_AccountNDId_FK");
            DropColumn("dbo.Tb_Trav_Card", "Cat_AccountNDId_FK");
        }
    }
}
