using ConsolClientApp.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsolClientApp.ViewModel
{
    public class TargetUnitDB : BaseDB
    {
        protected override BaseEntity NewEntity()
        {
            return new TargetUnit(0, "", 0);
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            TargetUnit unit = entity as TargetUnit;
            unit.Id = (int)reader["Id"];
            unit.UnitName = reader["UnitName"].ToString();
            unit.RequiredRank = (int)reader["RequiredRank"];
            return unit;
        }

        public List<TargetUnit> SelectAll()
        {
            command.CommandText = "SELECT * FROM TargetUnits";
            return base.Select().Cast<TargetUnit>().ToList();
        }

        public TargetUnit SelectById(int id)
        {
            command.CommandText = $"SELECT * FROM TargetUnits WHERE Id = {id}";
            List<TargetUnit> list = base.Select().Cast<TargetUnit>().ToList();
            return list.Count > 0 ? list[0] : null;
        }

        public int Insert(TargetUnit unit)
        {
            string sqlStr = $"INSERT INTO TargetUnits (UnitName, RequiredRank) VALUES (N'{unit.UnitName}', {unit.RequiredRank})";
            return base.SaveChanges(sqlStr);
        }

        public int Update(TargetUnit unit)
        {
            string sqlStr = $"UPDATE TargetUnits SET UnitName = N'{unit.UnitName}', RequiredRank = {unit.RequiredRank} WHERE Id = {unit.Id}";
            return base.SaveChanges(sqlStr);
        }

        public int Delete(TargetUnit unit)
        {
            string sqlStr = $"DELETE FROM TargetUnits WHERE Id = {unit.Id}";
            return base.SaveChanges(sqlStr);
        }
    }
}
