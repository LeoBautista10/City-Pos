namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Add_ItemsDenied_fields : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_POSItems_Denied", "Atributo_Cat_Classification1Id_FK", c => c.Int());
            AddColumn("dbo.Tb_POSItems_Denied", "Model_Cat_Classification4Id_FK", c => c.Int());
            AddColumn("dbo.Tb_POSItems_Denied", "Cat_SubGroupId_FK", c => c.Int());
            AddColumn("dbo.Tb_POSItems_Denied", "Cat_ThirdGroupId_FK", c => c.Int());
            CreateIndex("dbo.Tb_POSItems_Denied", "Atributo_Cat_Classification1Id_FK");
            CreateIndex("dbo.Tb_POSItems_Denied", "Model_Cat_Classification4Id_FK");
            CreateIndex("dbo.Tb_POSItems_Denied", "Cat_SubGroupId_FK");
            CreateIndex("dbo.Tb_POSItems_Denied", "Cat_ThirdGroupId_FK");
            AddForeignKey("dbo.Tb_POSItems_Denied", "Atributo_Cat_Classification1Id_FK", "dbo.Tb_Cat_Art_Classification_1", "Id");
            AddForeignKey("dbo.Tb_POSItems_Denied", "Model_Cat_Classification4Id_FK", "dbo.Tb_Cat_Art_Classification_4", "Id");
            AddForeignKey("dbo.Tb_POSItems_Denied", "Cat_SubGroupId_FK", "dbo.Tb_Cat_SubGroup", "Id");
            AddForeignKey("dbo.Tb_POSItems_Denied", "Cat_ThirdGroupId_FK", "dbo.Tb_Cat_ThirdGroup", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_POSItems_Denied", "Cat_ThirdGroupId_FK", "dbo.Tb_Cat_ThirdGroup");
            DropForeignKey("dbo.Tb_POSItems_Denied", "Cat_SubGroupId_FK", "dbo.Tb_Cat_SubGroup");
            DropForeignKey("dbo.Tb_POSItems_Denied", "Model_Cat_Classification4Id_FK", "dbo.Tb_Cat_Art_Classification_4");
            DropForeignKey("dbo.Tb_POSItems_Denied", "Atributo_Cat_Classification1Id_FK", "dbo.Tb_Cat_Art_Classification_1");
            DropIndex("dbo.Tb_POSItems_Denied", new[] { "Cat_ThirdGroupId_FK" });
            DropIndex("dbo.Tb_POSItems_Denied", new[] { "Cat_SubGroupId_FK" });
            DropIndex("dbo.Tb_POSItems_Denied", new[] { "Model_Cat_Classification4Id_FK" });
            DropIndex("dbo.Tb_POSItems_Denied", new[] { "Atributo_Cat_Classification1Id_FK" });
            DropColumn("dbo.Tb_POSItems_Denied", "Cat_ThirdGroupId_FK");
            DropColumn("dbo.Tb_POSItems_Denied", "Cat_SubGroupId_FK");
            DropColumn("dbo.Tb_POSItems_Denied", "Model_Cat_Classification4Id_FK");
            DropColumn("dbo.Tb_POSItems_Denied", "Atributo_Cat_Classification1Id_FK");
        }
    }
}
