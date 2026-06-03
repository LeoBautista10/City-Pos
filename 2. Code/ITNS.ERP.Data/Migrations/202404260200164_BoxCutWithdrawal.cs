namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class BoxCutWithdrawal : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_POS_BoxCutWithdrawal",
                c => new
                    {
                        POS_BoxCutId_FK = c.Int(nullable: false),
                        POS_WithdrawalId_FK = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.POS_BoxCutId_FK, t.POS_WithdrawalId_FK })
                .ForeignKey("dbo.Tb_POS_BoxCut", t => t.POS_BoxCutId_FK)
                .ForeignKey("dbo.Tb_POS_Withdrawal", t => t.POS_WithdrawalId_FK)
                .Index(t => t.POS_BoxCutId_FK)
                .Index(t => t.POS_WithdrawalId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_POS_BoxCutWithdrawal", "POS_WithdrawalId_FK", "dbo.Tb_POS_Withdrawal");
            DropForeignKey("dbo.Tb_POS_BoxCutWithdrawal", "POS_BoxCutId_FK", "dbo.Tb_POS_BoxCut");
            DropIndex("dbo.Tb_POS_BoxCutWithdrawal", new[] { "POS_WithdrawalId_FK" });
            DropIndex("dbo.Tb_POS_BoxCutWithdrawal", new[] { "POS_BoxCutId_FK" });
            DropTable("dbo.Tb_POS_BoxCutWithdrawal");
        }
    }
}
