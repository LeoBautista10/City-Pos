namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MDRWinLossHistoryAddCurrency : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Re_WinLostHistory", "CurrencyId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Re_WinLostHistory", "CurrencyId_FK");
            AddForeignKey("dbo.Tb_Re_WinLostHistory", "CurrencyId_FK", "dbo.Tb_Cat_Currency", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Re_WinLostHistory", "CurrencyId_FK", "dbo.Tb_Cat_Currency");
            DropIndex("dbo.Tb_Re_WinLostHistory", new[] { "CurrencyId_FK" });
            DropColumn("dbo.Tb_Re_WinLostHistory", "CurrencyId_FK");
        }
    }
}
