using ConsolClientApp.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsolClientApp.ViewModel
{
    public class GroupManagementService
    {
        public bool UpdateGroupWithNotifications(
            Coach actingCoach,
            TrainingGroup updatedGroup,
            TrainingGroupDB groupDB,
            GroupRegistrationDB registrationDB,
            NotificationDB notificationDB)
        {
            if (actingCoach == null || updatedGroup == null || updatedGroup.Coach == null)
            {
                return false;
            }
            else if (updatedGroup.Coach.Id != actingCoach.Id)
            {
                return false;
            }
            else
            {
                TrainingGroup existing = groupDB.SelectById(updatedGroup.Id);

                if (existing == null || existing.Coach == null || existing.Coach.Id != actingCoach.Id)
                {
                    return false;
                }
                else
                {
                    var changes = new List<string>();

                    if (existing.Price != updatedGroup.Price)
                    {
                        changes.Add($"monthly price: {existing.Price} -> {updatedGroup.Price}");
                    }
                    else
                    {
                    }

                    if (!string.Equals(existing.Place, updatedGroup.Place, StringComparison.Ordinal))
                    {
                        changes.Add($"meeting place: {existing.Place} -> {updatedGroup.Place}");
                    }
                    else
                    {
                    }

                    if (existing.IsActive != updatedGroup.IsActive)
                    {
                        string oldStatus = existing.IsActive ? "active" : "disactive";
                        string newStatus = updatedGroup.IsActive ? "active" : "disactive";
                        changes.Add($"status: {oldStatus} -> {newStatus}");
                    }
                    else
                    {
                    }

                    groupDB.Update(updatedGroup);
                    int affected = groupDB.SaveChanges();

                    if (affected <= 0)
                    {
                        return false;
                    }
                    else
                    {
                        if (changes.Count > 0)
                        {
                            List<GroupRegistration> activeRegistrations = registrationDB
                                .SelectAll()
                                .Where(r => r.Group != null && r.Group.Id == updatedGroup.Id && r.Status == "Active")
                                .ToList();

                            string message = $"updating group ditales '{updatedGroup.GroupName}': {string.Join(" | ", changes)}";

                            foreach (var reg in activeRegistrations)
                            {
                                if (reg.Trainee == null)
                                {
                                }
                                else
                                {
                                    var notification = new Notification(
                                        0,
                                        reg.Trainee,
                                        updatedGroup,
                                        "update in chat group",
                                        message,
                                        DateTime.Now,
                                        false
                                    );
                                    notificationDB.Insert(notification);
                                }
                            }

                            if (activeRegistrations.Count > 0)
                            {
                                notificationDB.SaveChanges();
                            }
                            else
                            {
                            }
                        }
                        else
                        {
                        }
                        return true;
                    }
                }
            }
        }
    }
}
