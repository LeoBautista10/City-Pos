namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class PPinvoice_Subgroup : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PP_Invoice", "Cat_SubGroupId_FK", c => c.Int());
            CreateIndex("dbo.Tb_PP_Invoice", "Cat_SubGroupId_FK");
            AddForeignKey("dbo.Tb_PP_Invoice", "Cat_SubGroupId_FK", "dbo.Tb_Cat_SubGroup", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PP_Invoice", "Cat_SubGroupId_FK", "dbo.Tb_Cat_SubGroup");
            DropIndex("dbo.Tb_PP_Invoice", new[] { "Cat_SubGroupId_FK" });
            DropColumn("dbo.Tb_PP_Invoice", "Cat_SubGroupId_FK");
        }
    }
}
