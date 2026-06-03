namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Series_Folios : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Tb_Sv_Folios", "ContractId_FK", "dbo.Tb_Sv_Contract");
            DropIndex("dbo.Tb_Sv_Folios", new[] { "ContractId_FK" });
            AddColumn("dbo.Tb_Sv_Folios", "Contract_SeriesId_Fk", c => c.Int());
            CreateIndex("dbo.Tb_Sv_Folios", "Contract_SeriesId_Fk");
            AddForeignKey("dbo.Tb_Sv_Folios", "Contract_SeriesId_Fk", "dbo.Tb_Sv_Contract_Series", "Id");
            DropColumn("dbo.Tb_Sv_Folios", "ContractId_FK");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_Sv_Folios", "ContractId_FK", c => c.Int());
            DropForeignKey("dbo.Tb_Sv_Folios", "Contract_SeriesId_Fk", "dbo.Tb_Sv_Contract_Series");
            DropIndex("dbo.Tb_Sv_Folios", new[] { "Contract_SeriesId_Fk" });
            DropColumn("dbo.Tb_Sv_Folios", "Contract_SeriesId_Fk");
            CreateIndex("dbo.Tb_Sv_Folios", "ContractId_FK");
            AddForeignKey("dbo.Tb_Sv_Folios", "ContractId_FK", "dbo.Tb_Sv_Contract", "Id");
        }
    }
}
