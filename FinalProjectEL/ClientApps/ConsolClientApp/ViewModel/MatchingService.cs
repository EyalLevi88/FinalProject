using ConsolClientApp.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsolClientApp.ViewModel
{
    public class MatchResult
    {
        public TrainingGroup Group { get; set; }
        public int Score { get; set; }
        public List<string> Reasons { get; set; } = new List<string>();
    }

    public class MatchingService
    {
        public List<MatchResult> RecommendGroups(Trainee trainee, IEnumerable<TrainingGroup> groups)
        {
            if (trainee == null || groups == null)
                return new List<MatchResult>();

            int traineeAge = trainee.Age;

            int traineeAreaId;
            if (trainee.Area != null)
            {
                traineeAreaId = trainee.Area.Id;
            }
            else
            {
                traineeAreaId = -1;
            }
            int traineeTargetId;
            int requiredRank;
            if (trainee.Target != null)
            {
                traineeTargetId = trainee.Target.Id;
                requiredRank = trainee.Target.RequiredRank;
            }
            else
            {
                traineeTargetId = -1;
                requiredRank = 0;
            }

            int traineeRank;
            if (trainee.Level != null)
            {
                traineeRank = trainee.Level.LevelRank;
            }
            else
            {
                traineeRank = 0;
            }
            var results = new List<MatchResult>();

            foreach (var group in groups.Where(g => g != null && g.IsActive))
            {
                if (group.MinAge > 0 && traineeAge < group.MinAge)
                    continue;
                if (group.MaxAge > 0 && traineeAge > group.MaxAge)
                    continue;

                int score = 0;
                var reasons = new List<string>();

                if (group.Area != null && group.Area.Id == traineeAreaId)
                {
                    score += 35;
                    reasons.Add("place match");
                }

                if (!string.IsNullOrWhiteSpace(trainee.City) &&
                    !string.IsNullOrWhiteSpace(group.City) &&
                    group.City.Trim().Equals(trainee.City.Trim(), System.StringComparison.OrdinalIgnoreCase))
                {
                    score += 15;
                    reasons.Add("city match");
                }

                if (group.Target != null && group.Target.Id == traineeTargetId)
                {
                    score += 30;
                    reasons.Add("goal match");
                }

                if (traineeRank >= requiredRank)
                {
                    score += 15;
                    reasons.Add("level for unit match");
                }
                else
                {
                    score -= 10;
                    reasons.Add("level too low for unit");
                }

                if (trainee.HasExperience)
                {
                    score += 5;
                    reasons.Add("bonus past experience");
                }

                results.Add(new MatchResult
                {
                    Group = group,
                    Score = score,
                    Reasons = reasons
                });
            }

            return results
                .OrderByDescending(r => r.Score)
                .ThenBy(r => r.Group.Price)
                .ToList();
        }
    }
}
