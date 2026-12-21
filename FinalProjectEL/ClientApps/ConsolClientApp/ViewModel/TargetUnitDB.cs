using ConsolClientApp.Model;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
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
            TargetUnit unit = entity as TargetUnit;
            cmd.CommandText = "INSERT INTO TargetUnits (UnitName, RequiredRank) VALUES (@UnitName, @RequiredRank)";
            cmd.Parameters.AddWithValue("@UnitName", unit.UnitName);
            cmd.Parameters.AddWithValue("@RequiredRank", unit.RequiredRank);
        }

        protected override void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd)
        {
            TargetUnit unit = entity as TargetUnit;
            cmd.CommandText = "UPDATE TargetUnits SET UnitName = @UnitName, RequiredRank = @RequiredRank WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@UnitName", unit.UnitName);
            cmd.Parameters.AddWithValue("@RequiredRank", unit.RequiredRank);
            cmd.Parameters.AddWithValue("@Id", unit.Id);
        }

        protected override void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd)
        {
            TargetUnit unit = entity as TargetUnit;
            cmd.CommandText = "DELETE FROM TargetUnits WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@Id", unit.Id);
        }
    }
}
