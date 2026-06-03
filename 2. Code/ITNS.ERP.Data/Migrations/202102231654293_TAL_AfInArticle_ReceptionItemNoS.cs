namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class TAL_AfInArticle_ReceptionItemNoS : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Article", "IsAsset", c => c.Boolean(nullable: false, defaultValue:false));
            AddColumn("dbo.Tb_RE_ReceptionItem", "NoSerialized", c => c.String(maxLength: 300));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_RE_ReceptionItem", "NoSerialized");
            DropColumn("dbo.Tb_Cat_Article", "IsAsset");
        }
    }
}
