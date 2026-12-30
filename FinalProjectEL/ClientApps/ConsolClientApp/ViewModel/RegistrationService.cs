using ConsolClientApp.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsolClientApp.ViewModel
{
    public class RegistrationService
    {
        public bool RegisterTrainee(
            Trainee trainee,
            TrainingGroup group,
            GroupRegistrationDB registrationDB,
            NotificationDB notificationDB)
        {
            if (trainee == null || group == null || registrationDB == null)
            {
                return false;
            }
            else if (!group.IsActive)
            {
                return false;
            }
            else
            {
                List<GroupRegistration> existingRegs = registrationDB
                    .SelectAll()
                    .Where(r => r.Trainee != null && r.Group != null &&
                                r.Trainee.Id == trainee.Id && r.Group.Id == group.Id)
                    .ToList();

                GroupRegistration activeOrWaiting = existingRegs.FirstOrDefault(r =>
                    string.Equals(r.Status, "Active", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(r.Status, "Waiting", StringComparison.OrdinalIgnoreCase));

                if (activeOrWaiting != null)
                {
                    // Duplicate active/waiting registration prevented
                    return false;
                }
                else
                {
                    int activeCount = registrationDB
                        .SelectAll()
                        .Count(r => r.Group != null && r.Group.Id == group.Id &&
                                    string.Equals(r.Status, "Active", StringComparison.OrdinalIgnoreCase));

                    string targetStatus = "Active";
                    if (group.MaxParticipants > 0 && activeCount >= group.MaxParticipants)
                    {
                        targetStatus = "Waiting";
                    }
                    else
                    {
                        targetStatus = "Active";
                    }

                    GroupRegistration cancelledReg = existingRegs.FirstOrDefault(r =>
                        string.Equals(r.Status, "Cancelled", StringComparison.OrdinalIgnoreCase));

                    if (cancelledReg != null)
                    {
                        cancelledReg.Status = targetStatus;
                        cancelledReg.RegistrationDate = DateTime.Now;
                        registrationDB.Update(cancelledReg);
                    }
                    else
                    {
                        GroupRegistration newReg = new GroupRegistration(
                            0,
                            trainee,
                            group,
                            DateTime.Now,
                            targetStatus
                        );
                        registrationDB.Insert(newReg);
                    }

                    int affected = registrationDB.SaveChanges();

                    if (affected <= 0)
                    {
                        return false;
                    }
                    else
                    {
                        if (notificationDB != null)
                        {
                            string title = "Group registration update";
                            string body = targetStatus == "Active"
                                ? $"Registration confirmed for group '{group.GroupName}'."
                                : $"Group '{group.GroupName}' is full. Added to waiting list.";

                            Notification note = new Notification(
                                0,
                                trainee,
                                group,
                                title,
                                body,
                                DateTime.Now,
                                false
                            );
                            notificationDB.Insert(note);
                            notificationDB.SaveChanges();
                        }
                        else
                        {
                        }

                        return true;
                    }
                }
            }
        }

        public bool CancelRegistration(
            int registrationId,
            GroupRegistrationDB registrationDB,
            NotificationDB notificationDB)
        {
            if (registrationDB == null || registrationId <= 0)
            {
                return false;
            }
            else
            {
                GroupRegistration reg = registrationDB.SelectById(registrationId);

                if (reg == null)
                {
                    return false;
                }
                else if (string.Equals(reg.Status, "Cancelled", StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }
                else
                {
                    bool wasActive = string.Equals(reg.Status, "Active", StringComparison.OrdinalIgnoreCase);
                    int groupId = reg.Group != null ? reg.Group.Id : 0;

                    reg.Status = "Cancelled";
                    registrationDB.Update(reg);
                    int affected = registrationDB.SaveChanges();

                    if (affected <= 0)
                    {
                        return false;
                    }
                    else
                    {
                        if (wasActive && groupId > 0)
                        {
                            GroupRegistration nextWaiting = registrationDB
                                .SelectAll()
                                .Where(r => r.Group != null && r.Group.Id == groupId &&
                                            string.Equals(r.Status, "Waiting", StringComparison.OrdinalIgnoreCase))
                                .OrderBy(r => r.RegistrationDate)
                                .FirstOrDefault();

                            if (nextWaiting != null)
                            {
                                nextWaiting.Status = "Active";
                                registrationDB.Update(nextWaiting);
                                registrationDB.SaveChanges();

                                if (notificationDB != null && nextWaiting.Trainee != null)
                                {
                                    Notification note = new Notification(
                                        0,
                                        nextWaiting.Trainee,
                                        nextWaiting.Group,
                                        "Spot available",
                                        $"You were moved from waiting list to Active in '{nextWaiting.Group.GroupName}'.",
                                        DateTime.Now,
                                        false
                                    );
                                    notificationDB.Insert(note);
                                    notificationDB.SaveChanges();
                                }
                                else
                                {
                                }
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
