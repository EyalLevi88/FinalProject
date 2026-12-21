using ConsolClientApp.Model;
using System;
using System.Collections.Generic;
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
            List<Area> list = base.Select().Cast<Area>().ToList();
            return list;
        }

        public Area SelectById(int id)
        {
            command.CommandText = $"SELECT * FROM Areas WHERE Id = {id}";
            List<Area> list = base.Select().Cast<Area>().ToList();
            return list.Count > 0 ? list[0] : null;
        }
        public int Insert(Area area)
        {
            string sqlStr = $"INSERT INTO Areas (AreaName) VALUES (N'{area.AreaName}')";
            return base.SaveChanges(sqlStr);
        }

        public int Update(Area area)
        {
            string sqlStr = $"UPDATE Areas SET AreaName = N'{area.AreaName}' WHERE Id = {area.Id}";
            return base.SaveChanges(sqlStr);
        }

        public int Delete(Area area)
        {
            string sqlStr = $"DELETE FROM Areas WHERE Id = {area.Id}";
            return base.SaveChanges(sqlStr);
        }
    }
}
