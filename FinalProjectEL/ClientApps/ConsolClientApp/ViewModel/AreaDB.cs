using ConsolClientApp.Model;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsolClientApp.ViewModel
{
    public class AreaDB : BaseDB
    {
        protected override BaseEntity NewEntity()
        {
            return new Area(0, "");
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Area area = entity as Area;
            area.Id = (int)reader["Id"];
            area.AreaName = reader["AreaName"].ToString();
            return area;
        }

        public List<Area> SelectAll()
        {
            command.CommandText = "SELECT * FROM Areas";
            return base.Select().Cast<Area>().ToList();
        }

        public Area SelectById(int id)
        {
            command.CommandText = $"SELECT * FROM Areas WHERE Id = {id}";
            List<Area> list = base.Select().Cast<Area>().ToList();
            if (list.Count > 0)
            {
                return list[0];
            }
            else
            {
                return null;
            }
        }
        protected override void CreateInsertSQL(BaseEntity entity, SqlCommand cmd)
        {
            Area area = entity as Area;
            cmd.CommandText = "INSERT INTO Areas (AreaName) VALUES (@AreaName)";
            cmd.Parameters.AddWithValue("@AreaName", area.AreaName);
        }

        protected override void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd)
        {
            Area area = entity as Area;
            cmd.CommandText = "UPDATE Areas SET AreaName = @AreaName WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@AreaName", area.AreaName);
            cmd.Parameters.AddWithValue("@Id", area.Id);
        }

        protected override void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd)
        {
            Area area = entity as Area;
            cmd.CommandText = "DELETE FROM Areas WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@Id", area.Id);
        }
    }
}
