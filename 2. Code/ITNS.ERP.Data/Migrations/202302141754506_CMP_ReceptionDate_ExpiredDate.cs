namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CMP_ReceptionDate_ExpiredDate : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_TransformationMaterialItem", "ReceptionDate", c => c.DateTime(nullable: false));
            AddColumn("dbo.Tb_TransformationMaterialItem", "ExpireDate", c => c.DateTime(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_TransformationMaterialItem", "ExpireDate");
            DropColumn("dbo.Tb_TransformationMaterialItem", "ReceptionDate");
        }
    }
}
