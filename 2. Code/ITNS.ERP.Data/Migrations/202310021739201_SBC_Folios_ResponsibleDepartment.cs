namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Folios_ResponsibleDepartment : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Sv_Folios", "ResponsibleDepartment", c => c.Int(nullable: false, defaultValue:1));
            AddColumn("dbo.Tb_Sv_Folios", "Cat_CustomerId_FK", c => c.Int());
            AlterColumn("dbo.Tb_Sv_Folios", "Folio", c => c.Int(nullable: false,defaultValue:-1));
            CreateIndex("dbo.Tb_Sv_Folios", "Cat_CustomerId_FK");
            AddForeignKey("dbo.Tb_Sv_Folios", "Cat_CustomerId_FK", "dbo.Tb_Cat_Customer", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Sv_Folios", "Cat_CustomerId_FK", "dbo.Tb_Cat_Customer");
            DropIndex("dbo.Tb_Sv_Folios", new[] { "Cat_CustomerId_FK" });
            AlterColumn("dbo.Tb_Sv_Folios", "Folio", c => c.Int());
            DropColumn("dbo.Tb_Sv_Folios", "Cat_CustomerId_FK");
            DropColumn("dbo.Tb_Sv_Folios", "ResponsibleDepartment");
        }
    }
}
