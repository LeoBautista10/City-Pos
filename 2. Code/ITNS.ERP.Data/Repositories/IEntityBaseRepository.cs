using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions; 

namespace ITNS.ERP.Data.Repositories
{
    public interface IEntityBaseRepository<T>
    {
        IQueryable<T> AllIncluding(params Expression<Func<T, object>>[] includeProperties);
        IQueryable<T> All { get; }
        IQueryable<T> GetAll();
        IQueryable<T> FindBy(Expression<Func<T, bool>> predicate);
        T GetSingle(Expression<Func<T, bool>> predicate);
        T GetSingle(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includeProperties);
        void Add(T entity);
        void AddRange(IEnumerable<T> entities);
        void Edit(T entity);
        void Delete(T entity);
        void DeleteWhere(Expression<Func<T, bool>> predicate);
        void RemoveRange(IEnumerable<T> entities);
        List<T> ExecuteStoreProcedure(string NameStoreProcedure, Dictionary<string, object> Parameters);
        int ExecuteSqlCommand(string SqlQuery, Dictionary<string, object> Parameters);
        List<T> ExecuteSqlCommandList(string SqlQuery, Dictionary<string, object> Parameters);
        bool Any(Expression<Func<T, bool>> predicate);
    }
}

