namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_POSITem_Add_TiempoAIre : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_POSItems", "Cat_CellPhoneMinutesId_FK", c => c.Int());
            CreateIndex("dbo.Tb_SA_POSItems", "Cat_CellPhoneMinutesId_FK");
            AddForeignKey("dbo.Tb_SA_POSItems", "Cat_CellPhoneMinutesId_FK", "dbo.Tb_Cat_RetailCellPhoneMinutes", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_SA_POSItems", "Cat_CellPhoneMinutesId_FK", "dbo.Tb_Cat_RetailCellPhoneMinutes");
            DropIndex("dbo.Tb_SA_POSItems", new[] { "Cat_CellPhoneMinutesId_FK" });
            DropColumn("dbo.Tb_SA_POSItems", "Cat_CellPhoneMinutesId_FK");
        }
    }
}
