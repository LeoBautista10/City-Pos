using ITNS.ERP.Data.Infrastructure;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;


namespace ITNS.ERP.Data.Repositories
{
    public class EntityBaseRepository<T> : IEntityBaseRepository<T>
            where T : class, new()
    {

        private ERPContext dataContext;

        #region Properties
        protected IDbFactory DbFactory
        {
            get;
            private set;
        }

        protected ERPContext DbContext
        {
            get { return dataContext ?? (dataContext = DbFactory.Init()); }
        }
        public EntityBaseRepository(IDbFactory dbFactory)
        {
            DbFactory = dbFactory;
        }
        #endregion

        public virtual IQueryable<T> GetAll()
        {
            return DbContext.Set<T>();
        }

        public virtual IQueryable<T> All
        {
            get
            {
                return GetAll();
            }
        }

        public virtual IQueryable<T> AllIncluding(params Expression<Func<T, object>>[] includeProperties)
        {
            IQueryable<T> query = DbContext.Set<T>();
            foreach (var includeProperty in includeProperties)
            {
                query = query.Include(includeProperty);
            }
            return query;
        }

        public virtual IQueryable<T> FindBy(Expression<Func<T, bool>> predicate)
        {
            //DbContext.Database.Log = s => System.Diagnostics.Debug.WriteLine(s);

            return DbContext.Set<T>().Where(predicate);
        }

        public virtual bool Any(Expression<Func<T, bool>> predicate)
        {
            //DbContext.Database.Log = s => System.Diagnostics.Debug.WriteLine(s);
            return DbContext.Set<T>().Any(predicate);
        }

        public virtual T GetSingle(Expression<Func<T, bool>> predicate)
        {
            return DbContext.Set<T>().FirstOrDefault(predicate);
        }

        public T GetSingle(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includeProperties)
        {
            IQueryable<T> query = DbContext.Set<T>();
            foreach (var includeProperty in includeProperties)
            {
                query = query.Include(includeProperty);
            }

            return query.Where(predicate).FirstOrDefault();
        }

        public virtual void Add(T entity)
        {
            DbEntityEntry dbEntityEntry = DbContext.Entry<T>(entity);
            DbContext.Set<T>().Add(entity);
        }

        public virtual void AddRange(IEnumerable<T> entities)
        {
            DbContext.Set<T>().AddRange(entities);
        }

     
        public virtual void Edit(T entity)
        {
            DbEntityEntry dbEntityEntry = DbContext.Entry<T>(entity);
            dbEntityEntry.State = EntityState.Modified;
        }

        public virtual void Delete(T entity)
        {
            DbEntityEntry dbEntityEntry = DbContext.Entry<T>(entity);
            dbEntityEntry.State = EntityState.Deleted;
        }

        public virtual void DeleteWhere(Expression<Func<T, bool>> predicate)
        {
            IQueryable<T> entities = DbContext.Set<T>().Where(predicate);

            foreach (var entity in entities)
            {
                DbContext.Entry<T>(entity).State = EntityState.Deleted;
            }
        }

        public virtual void RemoveRange(IEnumerable<T> entities)
        {
            DbContext.Set<T>().RemoveRange(entities);
        }

        public List<T> ExecuteStoreProcedure(string NameStoreProcedure, Dictionary<string, object> Parameters)
        {
            List<T> Result = new List<T>();
            var cmd = DbContext.Database.Connection.CreateCommand();
            cmd.CommandText = NameStoreProcedure;
            DbContext.Database.Connection.Open();
            try
            {
                foreach (KeyValuePair<string, object> x in Parameters)
                {

                    var param = cmd.CreateParameter();
                    param.ParameterName = string.Format("@{0}", x.Key);
                    param.Value = x.Value;
                    cmd.Parameters.Add(param);

                }
                cmd.CommandType = CommandType.StoredProcedure;
                var reader = cmd.ExecuteReader();

                do
                {
                    try
                    {
                        bool findValues = false;

                        T obj = default(T);
                        while (reader.Read())
                        {
                            obj = Activator.CreateInstance<T>();
                            foreach (PropertyInfo prop in obj.GetType().GetProperties())
                            {
                                if (!object.Equals(reader[prop.Name], DBNull.Value))
                                {
                                    prop.SetValue(obj, reader[prop.Name], null);
                                }
                            }
                            Result.Add(obj);
                        }
                        if (findValues)
                            break;

                    }
                    catch (Exception e)
                    {
                        return null;
                    }

                } while (reader.NextResult());

            }
            catch (Exception e)
            {
                return null;
            }
            finally {
                DbContext.Database.Connection.Close();
            }
            
            return Result;

        }

        public virtual int ExecuteSqlCommand(string SqlQuery, Dictionary<string, object> Parameters)
        {
            int rowsAffected = 0;
            var cmd = DbContext.Database.Connection.CreateCommand();
            cmd.CommandText = SqlQuery;
            
            foreach (KeyValuePair<string, object> x in Parameters)
            {

                var param = cmd.CreateParameter();
                param.ParameterName = string.Format("@{0}", x.Key);
                param.Value = x.Value;
                cmd.Parameters.Add(param);

            }

            try
            {

                DbContext.Database.Connection.Open();
                 rowsAffected = cmd.ExecuteNonQuery();
                Console.WriteLine("RowsAffected: {0}", rowsAffected);

            }
            finally
            {
                DbContext.Database.Connection.Close();
            }
            
            return rowsAffected;

            //int noOfRowUpdated=   DbContext.Database.ExecuteSqlCommand(SqlQuery);
            //return noOfRowUpdated;
        }


        public virtual List<T> ExecuteSqlCommandList(string SqlQuery, Dictionary<string, object> Parameters)
        {
            List<T> Result = new List<T>();
            var cmd = DbContext.Database.Connection.CreateCommand();
            cmd.CommandText = SqlQuery;

            foreach (KeyValuePair<string, object> x in Parameters)
            {

                var param = cmd.CreateParameter();
                param.ParameterName = string.Format("@{0}", x.Key);
                param.Value = x.Value;
                cmd.Parameters.Add(param);

            }

            try
            {

                DbContext.Database.Connection.Open();
                var reader = cmd.ExecuteReader();

                do
                {
                    try
                    {
                        bool findValues = false;

                        T obj = default(T);
                        while (reader.Read())
                        {
                            obj = Activator.CreateInstance<T>();
                            foreach (PropertyInfo prop in obj.GetType().GetProperties())
                            {
                                if (!object.Equals(reader[prop.Name], DBNull.Value))
                                {
                                    prop.SetValue(obj, reader[prop.Name], null);
                                }
                            }
                            Result.Add(obj);
                        }
                        if (findValues)
                            break;

                    }
                    catch (Exception e)
                    {
                        return null;
                    }

                } while (reader.NextResult());

            }
            finally
            {
                DbContext.Database.Connection.Close();
            }

            return Result; 
        }  
    }
}

