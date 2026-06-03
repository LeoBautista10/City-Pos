using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System.Collections.Generic;
using System.Linq;


namespace ITNS.ERP.Data.Extensions.Catalog
{
public static  class ArticleExtensions
    {
        public static bool CodeExists(this IEntityBaseRepository<Article> _ArticleRepository, int CompanyId, string Code, int? ArticleId)
        {
            bool _codeExists = false;

            _codeExists = _ArticleRepository.GetAll()
                .Any(a =>
                    a.Cat_CompanyId_FK == CompanyId
                    && a.Code == Code
                    && (ArticleId == null || a.Id != ArticleId)
                );

            return _codeExists;
        }

        public static IQueryable<Article> GetArticles(
            this IEntityBaseRepository<Article> _ArticleRepository
            ,int CompanyId
            ,int? TypeId
            ,int? ClassId
            ,int? GroupId
            , int? SubgruopId
            , int? TypeProductId
            ,int? ArticleId
            ,int? Brand
            ,int? Cl1
            ,int? Cl2
            ,int? Cl3
            ,int? Cl4
            ,int? Cl5
            , int? Cl6
            , int? Cl7
            , int? Cl8
            , int? Cl9
            , int? Cl10
            , int? Cl11
            , int? Cl12
            , int? Cl13
            , int? Cl14
            , int? Cl15
            , bool? Active
            ,int? users
            ,int? Group3Id
            , string Code= null
            , string Name = null
            )
        {
            return _ArticleRepository
                .FindBy(a =>
                    a.Cat_CompanyId_FK == CompanyId
                    && (a.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK != 6) || a.ArticleTypeProduct.Count()==0)
                    && (TypeId == null || a.Cat_TypeId_FK == TypeId)
                    && (ClassId == null || a.Cat_ClassId_FK == ClassId)
                    && (GroupId == null || a.SubGroup.Cat_GroupId_FK == GroupId)
                    && (SubgruopId == null || a.Cat_SubgroupId_FK== SubgruopId)
                    && (Group3Id == null || a.Cat_ThirdGroupId_FK == Group3Id)
                    && (TypeProductId == null || a.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK == TypeProductId))
                    && (ArticleId == null || a.Id == ArticleId)
                    && (Brand == null || a.Cat_BrandId_FK == Brand)
                    && (Cl1 == null || a.Cat_Classification_1Id_FK==Cl1)
                    && (Cl2 == null || a.Cat_Classification_2Id_FK == Cl2)
                    && (Cl3 == null || a.Cat_Classification_3Id_FK == Cl3)
                    && (Cl4 == null || a.Cat_Classification_4Id_FK == Cl4)
                    && (Cl5 == null || a.Cat_Classification_5Id_FK == Cl5)
                    && (Cl6 == null || a.Cat_Classification_6Id_FK == Cl6)
                    && (Cl7 == null || a.Cat_Classification_7Id_FK == Cl7)
                    && (Cl8 == null || a.Cat_Classification_8Id_FK == Cl8)
                    && (Cl9 == null || a.Cat_Classification_9Id_FK == Cl9)
                    && (Cl10 == null || a.Cat_Classification_10Id_FK == Cl10)
                    && (Cl11 == null || a.Cat_Classification_11Id_FK == Cl11)
                    && (Cl12 == null || a.Cat_Classification_12Id_FK == Cl12)
                    && (Cl13 == null || a.Cat_Classification_13Id_FK == Cl13)
                    && (Cl14 == null || a.Cat_Classification_14Id_FK == Cl14)
                    && (Cl15 == null || a.Cat_Classification_15Id_FK == Cl15)
                    && (Active==null || a.Active==Active)
                    &&(Code==null || a.Code==Code)
                    && (Name == "" || Name == null || a.Name.ToUpper().Contains(Name.ToUpper()) || a.Code.ToUpper().Contains(Name.ToUpper()) || a.Description.ToUpper().Contains(Name.ToUpper()))
                    && (users==null  || a.SubGroup.Group.UserGroup.Any(b => b.Admin_UserId_FK == users)) 
                );
        }

        public static IQueryable<Article> GetArticles(
      this IEntityBaseRepository<Article> _ArticleRepository
      , int CompanyId
      , int? TypeId
      , int? ClassId
      , int? GroupId
      , int? SubgruopId
      , List<int> TypeProductId
      , int? Brand
      , int? ArticleId
      , int? Cl1
      , int? Cl2
      , int? Cl3
      , int? Cl4
      , int? Cl5
      , bool? Active
      , int? Group3Id
      , string Code=null
      )
        {
        

            if (TypeProductId == null)
                TypeProductId = new List<int>();

            if (ArticleId != null && ArticleId != 0)
                return _ArticleRepository.FindBy(a => a.Id == ArticleId && a.Cat_CompanyId_FK == CompanyId);


            return _ArticleRepository
                .FindBy(a =>
                    a.Cat_CompanyId_FK == CompanyId
                    && (ArticleId==null || a.Id== ArticleId)
                    && (ClassId == null || a.Cat_ClassId_FK == ClassId)
                    && (TypeId == null || a.Cat_TypeId_FK == TypeId)
                    && (GroupId == null || a.SubGroup.Cat_GroupId_FK == GroupId)
                    && (SubgruopId == null || a.Cat_SubgroupId_FK == SubgruopId)
                    && (Group3Id == null || a.Cat_ThirdGroupId_FK == Group3Id)

                    && (TypeProductId.Count == 0 || a.ArticleTypeProduct.Any(b => TypeProductId.Contains(b.Sys_TypeProductId_FK)))
                    && (Brand == null || a.Cat_BrandId_FK == Brand)
                    && (Cl1 == null || a.Cat_Classification_1Id_FK == Cl1)
                    && (Cl2 == null || a.Cat_Classification_2Id_FK == Cl2)
                    && (Cl3 == null || a.Cat_Classification_3Id_FK == Cl3)
                    && (Cl4 == null || a.Cat_Classification_4Id_FK == Cl4)
                    && (Cl5 == null || a.Cat_Classification_5Id_FK == Cl5)
                    && (Active == null || a.Active == Active)
                    && (Code == null || a.Code == Code)

                );
        }



        public static int NextCode(this IEntityBaseRepository<Article> _ArticleRepository, int CompanyId)
        {
            var codigos = _ArticleRepository
                .FindBy(x => x.Cat_CompanyId_FK == CompanyId)
                .Select(x => x.Code)
                .ToList()
                .Select(n => int.TryParse(n, out int temp2) ? temp2 : (int?)null) 
                .Where(n => n.HasValue)
                .Select(n => n.Value)
                .ToList();

            return codigos.Any() ? codigos.Max() + 1 : 1;
        }





        public static int ArticleNextFolio(this IEntityBaseRepository<Model.Article> _ArticleRepository,
         IEntityBaseRepository<CompanySystemAlteration> _CompanySystemAlterationRepository, int CompanyId)
        {
            var bankData = _ArticleRepository.GetAll();

            if (bankData.Any())
                return bankData.Select(x => x.Code).ToList().Select(n => int.TryParse(n, out int temp2) ? temp2 : 0).Max() + 1;
            else
                return (int?)_CompanySystemAlterationRepository.GetSingle(a => a.Cat_CompanyId_FK == CompanyId).FolioArticle ?? 1000;
        }

    }
}
