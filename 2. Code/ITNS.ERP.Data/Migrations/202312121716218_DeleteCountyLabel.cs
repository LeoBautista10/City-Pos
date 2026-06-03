namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class DeleteCountyLabel : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Tb_Cat_Label_Info", "CountryAcId_FK", "dbo.Tb_Cat_Country");
            DropForeignKey("dbo.Tb_Cat_Label_Info", "CountryProId_FK", "dbo.Tb_Cat_Country");
            DropIndex("dbo.Tb_Cat_Label_Info", new[] { "CountryProId_FK" });
            DropIndex("dbo.Tb_Cat_Label_Info", new[] { "CountryAcId_FK" });
            DropColumn("dbo.Tb_Cat_Label_Info", "CountryProId_FK");
            DropColumn("dbo.Tb_Cat_Label_Info", "CountryAcId_FK");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_Cat_Label_Info", "CountryAcId_FK", c => c.Int());
            AddColumn("dbo.Tb_Cat_Label_Info", "CountryProId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Cat_Label_Info", "CountryAcId_FK");
            CreateIndex("dbo.Tb_Cat_Label_Info", "CountryProId_FK");
            AddForeignKey("dbo.Tb_Cat_Label_Info", "CountryProId_FK", "dbo.Tb_Cat_Country", "Id");
            AddForeignKey("dbo.Tb_Cat_Label_Info", "CountryAcId_FK", "dbo.Tb_Cat_Country", "Id");
        }
    }
}
