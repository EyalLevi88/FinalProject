using ConsolClientApp.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsolClientApp.ViewModel
{
    public class TrainingGroupDB : BaseDB
    {
        protected override BaseEntity NewEntity()
        {
            return new TrainingGroup(0, null, "", "", null, "", "", 0, 0, 0, null, true);
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            TrainingGroup group = entity as TrainingGroup;
            group.Id = (int)reader["Id"];
            group.GroupName = reader["GroupName"].ToString();
            group.Description = reader["Description"].ToString();
            group.City = reader["City"].ToString();
            group.Place = reader["Place"].ToString();
            group.Price = (decimal)reader["Price"];
            group.MinAge = (int)reader["MinAge"];
            group.MaxAge = (int)reader["MaxAge"];
            group.IsActive = (bool)reader["IsActive"];

            int coachId = (int)reader["CoachId"];
            int areaId = (int)reader["AreaId"];
            int targetId = (int)reader["TargetId"];

            group.Coach = new CoachDB().SelectById(coachId);
            group.Area = new AreaDB().SelectById(areaId);
            group.Target = new FitnessLevelDB().SelectById(targetId);

            return group;
        }

        public List<TrainingGroup> SelectAll()
        {
            command.CommandText = "SELECT * FROM TrainingGroups WHERE IsActive = 1";
            return base.Select().Cast<TrainingGroup>().ToList();
        }
        public TrainingGroup SelectById(int id)
        {
            command.CommandText = $"SELECT * FROM TrainingGroups WHERE Id = {id}";
            List<TrainingGroup> list = base.Select().Cast<TrainingGroup>().ToList();
            return list.Count > 0 ? list[0] : null;
        }
    }
}
