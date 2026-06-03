namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MetaMapVerification_Id : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_MetaMapReferencia", "MetaMapVerification_Id", c => c.String(maxLength: 50));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cre_MetaMapReferencia", "MetaMapVerification_Id");
        }
    }
}
