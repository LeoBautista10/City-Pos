namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_BankTransaction_origin_destination : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Bk_Transaction", "BankTrasactionDestinationId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Bk_Transaction", "BankTrasactionDestinationId_FK");
            AddForeignKey("dbo.Tb_Bk_Transaction", "BankTrasactionDestinationId_FK", "dbo.Tb_Bk_Transaction", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Bk_Transaction", "BankTrasactionDestinationId_FK", "dbo.Tb_Bk_Transaction");
            DropIndex("dbo.Tb_Bk_Transaction", new[] { "BankTrasactionDestinationId_FK" });
            DropColumn("dbo.Tb_Bk_Transaction", "BankTrasactionDestinationId_FK");
        }
    }
}
