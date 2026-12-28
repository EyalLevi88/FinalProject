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
        protected abstract BaseEntity NewEntity();
        protected abstract BaseEntity CreateModel(BaseEntity entity);

        protected abstract void CreateInsertSQL(BaseEntity entity, SqlCommand cmd);
        protected abstract void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd);
        protected abstract void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd);

        private static readonly string connectionString =
            $@"Data Source=(LocalDB)\MSSQLLocalDB;
            AttachDbFilename={Path.Combine(Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..")), "App_Data", "CFDB.mdf")};
            Integrated Security=True;
            Connect Timeout=30";

        protected SqlConnection connection;
        protected SqlCommand command;
        protected SqlDataReader reader;

        protected List<ChangeEntity> inserted = new List<ChangeEntity>();
        protected List<ChangeEntity> updated = new List<ChangeEntity>();
        protected List<ChangeEntity> deleted = new List<ChangeEntity>();

        public BaseDB()
        {
            connection = new SqlConnection(connectionString);
            command = new SqlCommand
            {
                Connection = connection,
                CommandType = CommandType.Text
            };
        }

        protected List<BaseEntity> Select()
        {
            List<BaseEntity> list = new List<BaseEntity>();
            try
            {
                command.Connection = connection;
                command.CommandType = CommandType.Text;
                connection.Open();
                reader = command.ExecuteReader();

                while (reader.Read())
                {
                    BaseEntity entity = NewEntity();
                    list.Add(CreateModel(entity));
                }
            }
            catch (Exception e)
            {
                System.Diagnostics.Debug.WriteLine(e.Message);
            }
            finally
            {
                if (reader != null) reader.Close();
                command.Parameters.Clear();
                if (connection.State == ConnectionState.Open) connection.Close();
            }
            return list;
        }

        public virtual void Insert(BaseEntity entity)
        {
            BaseEntity reqEntity = this.NewEntity();
            if (entity != null && entity.GetType() == reqEntity.GetType())
                inserted.Add(new ChangeEntity(this.CreateInsertSQL, entity));
        }

        public virtual void Update(BaseEntity entity)
        {
            BaseEntity reqEntity = this.NewEntity();
            if (entity != null && entity.GetType() == reqEntity.GetType())
                updated.Add(new ChangeEntity(this.CreateUpdateSQL, entity));
        }

        public virtual void Delete(BaseEntity entity)
        {
            BaseEntity reqEntity = this.NewEntity();
            if (entity != null && entity.GetType() == reqEntity.GetType())
                deleted.Add(new ChangeEntity(this.CreateDeleteSQL, entity));
        }

        public int SaveChanges()
        {
            int records_affected = 0;
            SqlTransaction trans = null;

            try
            {
                connection.Open();
                trans = connection.BeginTransaction();
                command.Transaction = trans;
                command.CommandType = CommandType.Text;

                // INSERT
                foreach (ChangeEntity item in inserted)
                {
                    command.Parameters.Clear();
                    item.CreateSql(item.Entity, command);
                    records_affected += command.ExecuteNonQuery();

                    command.Parameters.Clear();
                    command.CommandText = "SELECT SCOPE_IDENTITY()";
                    object scalar = command.ExecuteScalar();
                    if (scalar != null && scalar != DBNull.Value)
                    {
                        item.Entity.Id = Convert.ToInt32(scalar);
                    }
                }

                // UPDATE
                foreach (ChangeEntity item in updated)
                {
                    command.Parameters.Clear();
                    item.CreateSql(item.Entity, command);
                    records_affected += command.ExecuteNonQuery();
                }

                // DELETE
                foreach (ChangeEntity item in deleted)
                {
                    command.Parameters.Clear();
                    item.CreateSql(item.Entity, command);
                    records_affected += command.ExecuteNonQuery();
                }

                trans.Commit();

                inserted.Clear();
                updated.Clear();
                deleted.Clear();
            }
            catch (Exception e)
            {
                if (trans != null) trans.Rollback();
                records_affected = 0;
                System.Diagnostics.Debug.WriteLine(e.Message + "\nSQL: " + command.CommandText);
            }
            finally
            {
                command.Parameters.Clear();
                command.Transaction = null;
                if (connection.State == ConnectionState.Open)
                    connection.Close();
            }
            return records_affected;
        }
    }
}