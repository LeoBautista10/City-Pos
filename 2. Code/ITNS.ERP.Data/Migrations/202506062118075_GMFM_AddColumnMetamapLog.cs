namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class GMFM_AddColumnMetamapLog : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_MetaMapLog", "VerificationId", c => c.String(maxLength: 30));
            AddColumn("dbo.Tb_Cre_MetaMapLog", "VerificationStatus", c => c.String(maxLength: 50));
            AddColumn("dbo.Tb_Cre_MetaMapLog", "WorkFlowId", c => c.String(maxLength: 30));
            AddColumn("dbo.Tb_Cre_MetaMapLog", "IdentityId", c => c.String(maxLength: 30));
            AddColumn("dbo.Tb_Cre_MetaMapLog", "MetaMapIdReferencia", c => c.Int());
            AddColumn("dbo.Tb_Cre_MetaMapLog", "MetaMapReferencia", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cre_MetaMapLog", "MetaMapReferencia");
            DropColumn("dbo.Tb_Cre_MetaMapLog", "MetaMapIdReferencia");
            DropColumn("dbo.Tb_Cre_MetaMapLog", "IdentityId");
            DropColumn("dbo.Tb_Cre_MetaMapLog", "WorkFlowId");
            DropColumn("dbo.Tb_Cre_MetaMapLog", "VerificationStatus");
            DropColumn("dbo.Tb_Cre_MetaMapLog", "VerificationId");
        }
    }
}
