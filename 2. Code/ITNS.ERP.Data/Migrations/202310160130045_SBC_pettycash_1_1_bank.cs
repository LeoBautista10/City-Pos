namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_pettycash_1_1_bank : DbMigration
    {
        public override void Up()
        {
            RenameColumn(table: "dbo.Tb_Bk_PettyCash", name: "Id", newName: "BankId_FK");
            RenameIndex(table: "dbo.Tb_Bk_PettyCash", name: "IX_Id", newName: "IX_BankId_FK");
        }
        
        public override void Down()
        {
            RenameIndex(table: "dbo.Tb_Bk_PettyCash", name: "IX_BankId_FK", newName: "IX_Id");
            RenameColumn(table: "dbo.Tb_Bk_PettyCash", name: "BankId_FK", newName: "Id");
        }
    }
}
