namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ReceptionFileXItem : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Tb_RE_ReceptionFile", "RE_ReceptionId_FK", "dbo.Tb_RE_Reception");
            AddForeignKey("dbo.Tb_RE_ReceptionFile", "RE_ReceptionId_FK", "dbo.Tb_RE_ReceptionItem", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_RE_ReceptionFile", "RE_ReceptionId_FK", "dbo.Tb_RE_ReceptionItem");
            AddForeignKey("dbo.Tb_RE_ReceptionFile", "RE_ReceptionId_FK", "dbo.Tb_RE_Reception", "Id");
        }
    }
}
