using ConsolClientApp.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsolClientApp.ViewModel
{
public abstract class BaseDB
    {
        public static string ConnectionString { get; set; }

        public static List<ChangeEntity> inserted = new List<ChangeEntity>();
        public static List<ChangeEntity> updated = new List<ChangeEntity>(); // Updates + Deletes

        protected SqlConnection con;
        protected SqlCommand cmd;
        protected SqlDataReader rdr;

        public BaseDB()
        {
            con = new SqlConnection(ConnectionString);
            cmd = new SqlCommand();
            cmd.Connection = con;
        }

        protected abstract BaseEntity NewEntity();
        protected abstract BaseEntity CreateModel(BaseEntity entity, SqlDataReader reader);
        protected abstract void CreateInsertSQL(BaseEntity entity, SqlCommand cmd);
        protected abstract void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd);
        protected abstract void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd);

        public virtual void Insert(BaseEntity entity)
        {
            BaseEntity req = NewEntity();
            if (entity != null && req != null && entity.GetType() == req.GetType())
            {
                inserted.Add(new ChangeEntity(CreateInsertSQL, entity));
            }
        }

        public virtual void Update(BaseEntity entity)
        {
            BaseEntity req = NewEntity();
            if (entity != null && req != null && entity.GetType() == req.GetType())
            {
                updated.Add(new ChangeEntity(CreateUpdateSQL, entity));
            }
        }

        public virtual void Delete(BaseEntity entity)
        {
            BaseEntity req = NewEntity();
            if (entity != null && req != null && entity.GetType() == req.GetType())
            {
                updated.Add(new ChangeEntity(CreateDeleteSQL, entity));
            }
        }

        protected List<BaseEntity> Select()
        {
            List<BaseEntity> list = new List<BaseEntity>();
            try
            {
                cmd.Connection = con;
                con.Open();
                rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {
                    BaseEntity entity = CreateModel(NewEntity(), rdr);
                    if (entity != null)
                    {
                        list.Add(entity);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message + "\nSQL: " + cmd.CommandText);
            }
            finally
            {
                if (rdr != null) rdr.Close();
                if (con.State == ConnectionState.Open) con.Close();
            }
            return list;
        }

        protected async Task<List<BaseEntity>> SelectAsync(string sql, params SqlParameter[] parameters)
        {
            List<BaseEntity> list = new List<BaseEntity>();

            using (SqlConnection asyncCon = new SqlConnection(ConnectionString))
            using (SqlCommand asyncCmd = new SqlCommand(sql, asyncCon))
            {
                if (parameters != null && parameters.Length > 0)
                {
                    asyncCmd.Parameters.AddRange(parameters);
                }

                await asyncCon.OpenAsync();
                using (SqlDataReader reader = await asyncCmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        BaseEntity entity = CreateModel(NewEntity(), reader);
                        if (entity != null)
                        {
                            list.Add(entity);
                        }
                    }
                }
            }

            return list;
        }

        public static int SaveChanges()
        {
            int recordsAffected = 0;

            using (SqlConnection saveCon = new SqlConnection(ConnectionString))
            {
                saveCon.Open();
                SqlTransaction trans = saveCon.BeginTransaction();

                try
                {
                    using (SqlCommand saveCmd = new SqlCommand())
                    {
                        saveCmd.Connection = saveCon;
                        saveCmd.Transaction = trans;

                        foreach (ChangeEntity item in inserted)
                        {
                            saveCmd.Parameters.Clear();
                            saveCmd.CommandText = string.Empty;
                            item.CreateSql(item.Entity, saveCmd);
                            recordsAffected += saveCmd.ExecuteNonQuery();

                            saveCmd.Parameters.Clear();
                            saveCmd.CommandText = "SELECT SCOPE_IDENTITY()";
                            object scalar = saveCmd.ExecuteScalar();
                            if (scalar != null && scalar != DBNull.Value)
                            {
                                item.Entity.Id = Convert.ToInt32(scalar);
                            }
                        }

                        foreach (ChangeEntity item in updated)
                        {
                            saveCmd.Parameters.Clear();
                            saveCmd.CommandText = string.Empty;
                            item.CreateSql(item.Entity, saveCmd);
                            recordsAffected += saveCmd.ExecuteNonQuery();
                        }
                    }

                    trans.Commit();
                }
                catch (Exception ex)
                {
                    try { trans.Rollback(); } catch { }
                    recordsAffected = 0;
                    System.Diagnostics.Debug.WriteLine("save failed: " + ex.Message);
                }
                finally
                {
                    inserted.Clear();
                    updated.Clear();
                }
            }

            return recordsAffected;
        }

        public static async Task<int> SaveChangesAsync()
        {
            int recordsAffected = 0;

            using (SqlConnection saveCon = new SqlConnection(ConnectionString))
            {
                await saveCon.OpenAsync();
                SqlTransaction trans = saveCon.BeginTransaction();

                try
                {
                    using (SqlCommand saveCmd = new SqlCommand())
                    {
                        saveCmd.Connection = saveCon;
                        saveCmd.Transaction = trans;

                        foreach (ChangeEntity item in inserted)
                        {
                            saveCmd.Parameters.Clear();
                            saveCmd.CommandText = string.Empty;
                            item.CreateSql(item.Entity, saveCmd);
                            recordsAffected += await saveCmd.ExecuteNonQueryAsync();

                            saveCmd.Parameters.Clear();
                            saveCmd.CommandText = "SELECT SCOPE_IDENTITY()";
                            object scalar = await saveCmd.ExecuteScalarAsync();
                            if (scalar != null && scalar != DBNull.Value)
                            {
                                item.Entity.Id = Convert.ToInt32(scalar);
                            }
                        }

                        foreach (ChangeEntity item in updated)
                        {
                            saveCmd.Parameters.Clear();
                            saveCmd.CommandText = string.Empty;
                            item.CreateSql(item.Entity, saveCmd);
                            recordsAffected += await saveCmd.ExecuteNonQueryAsync();
                        }
                    }

                    trans.Commit();
                }
                catch (Exception ex)
                {
                    try { trans.Rollback(); } catch { }
                    recordsAffected = 0;
                    System.Diagnostics.Debug.WriteLine("save failed: " + ex.Message);
                }
                finally
                {
                    inserted.Clear();
                    updated.Clear();
                }
            }

            return recordsAffected;
        }
    }
}