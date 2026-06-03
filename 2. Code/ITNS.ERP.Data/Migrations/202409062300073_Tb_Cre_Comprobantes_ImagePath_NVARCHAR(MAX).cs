namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Tb_Cre_Comprobantes_ImagePath_NVARCHARMAX : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Cre_Comprobantes", "ImagePath", c => c.String(nullable: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cre_Comprobantes", "ImagePath", c => c.String(nullable: false, maxLength: 500));
        }
    }
}
