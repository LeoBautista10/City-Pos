namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_CreCodigoPostal_Cat_StateId_FK : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Tb_Cre_CodigoPostal", "Cat_CityId_FK", "dbo.Tb_Cat_City");
            DropIndex("dbo.Tb_Cre_CodigoPostal", new[] { "Cat_CityId_FK" });
            AddColumn("dbo.Tb_Cre_CodigoPostal", "Cat_StateId_FK", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cre_CodigoPostal", "Cat_StateId_FK");
            CreateIndex("dbo.Tb_Cre_CodigoPostal", "Cat_CityId_FK");
            AddForeignKey("dbo.Tb_Cre_CodigoPostal", "Cat_CityId_FK", "dbo.Tb_Cat_City", "Id");
        }
    }
}
