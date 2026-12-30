// Webbversion av CoachPresentationLayer/Services/DataLoaderService.cs:
// samma logik, men inga meddelanderutor när något lyckas (bara vid fel).
using Businesslayer;
using Entities.Model;
using System.Windows;

namespace CoachPresentation.Services
{
    public partial class DataLoaderService
    {
        public readonly EquipmentController _equipmentController;
        public readonly MemberController _memberController;
        public readonly EquipmentLoanController _equipmentLoanController;
        public readonly CoachController _coachController;
        public readonly TrainingSessionController _trainingSessionController;
        public readonly ParticipationController _participationController;
        public readonly LogInController _logInController;
        public DataLoaderService()
        {
            _equipmentController = ControllerLoaderService._equipmentController;
            _memberController = ControllerLoaderService._memberController;
            _equipmentLoanController = ControllerLoaderService._equipmentLoanController;
            _coachController = ControllerLoaderService._coachController;
            _trainingSessionController = ControllerLoaderService._trainingSessionController;
            _participationController = ControllerLoaderService._participationController;
            _logInController = ControllerLoaderService._logInController;
        }


        /// <summary>
        /// Lägger till, uppdaterar eller tar bort en entitet i databasen.
        /// </summary>
        /// <typeparam name="T">Typen av entitet som ska hanteras.</typeparam>
        /// <param name="entity">Entiteten som ska läggas till, uppdateras eller tas bort.</param>
        /// <param name="isUpdate">Anger om operationen är en uppdatering (true) eller inte (false).</param>
        /// <param name="isRemove">Anger om operationen är en borttagning (1) eller inte (0).</param>
        public void AddOrUpdateOrRemove<T>(T entity, bool isUpdate = false, int isRemove = 0)
        {
            #region "Add, Update, Remove | Member"
            if (entity is Member member)
            {
                if (!string.IsNullOrWhiteSpace(member.FirstName) &&
                    !string.IsNullOrWhiteSpace(member.LastName) &&
                    !string.IsNullOrWhiteSpace(member.UserName) &&
                    !string.IsNullOrWhiteSpace(member.Password) &&
                    !string.IsNullOrWhiteSpace(member.Email) &&
                    !string.IsNullOrWhiteSpace(member.PhoneNumber))
                {
                    if (isUpdate)
                    {
                        _memberController.UpdateMember(member);
                    }
                    else if (!isUpdate && isRemove == 1)
                    {
                        _memberController.RemoveMember(member);
                    }
                    else
                    {
                        _memberController.AddMember(member);
                    }
                    /* I föregående kod kallades LoadData metoden här. 
                     * Det bryter mot Single Responsibility Principle (SRP) 
                     * och därmed tog vi beslutet att kalla på metoderna 
                     * separat i respektive vy.*/
                }
                else
                {
                    MessageBox.Show("All input fields are required");
                }
            }
            #endregion
            else if (entity is Coach coach)
            {
                if (!string.IsNullOrWhiteSpace(coach.FirstName) &&
                    !string.IsNullOrWhiteSpace(coach.LastName) &&
                    !string.IsNullOrWhiteSpace(coach.UserName) &&
                    !string.IsNullOrWhiteSpace(coach.Password) &&
                    !string.IsNullOrWhiteSpace(coach.Specialization))
                {
                    _coachController.AddCoach(coach);
                }
                else
                {
                    MessageBox.Show("All input fields are required");
                }
            }
            #region "Add, Update, Remove | Equipment"
            else if (entity is Equipment equipment)
            {
                if (!string.IsNullOrWhiteSpace(equipment.EquipmentName) &&
                    !string.IsNullOrWhiteSpace(equipment.EquipmentCondition) &&
                    !string.IsNullOrWhiteSpace(equipment.Category) &&
                    !string.IsNullOrWhiteSpace(equipment.Quantity.ToString()))
                {
                    if (isUpdate)
                    {
                        _equipmentController.UpdateEquipment(equipment);
                    }
                    else if (!isUpdate && isRemove == 1)
                    {
                        _equipmentController.RemoveEquipment(equipment);
                    }
                    else
                    {
                        _equipmentController.AddEquipment(equipment);
                    }
                }
                else
                {
                    MessageBox.Show("All input fields are required");
                }
            }
            #endregion
            #region "Add or update or remove | TrainingSession"
            else if (entity is TrainingSession trainingSession)
            {
                if (!string.IsNullOrWhiteSpace(trainingSession.ActivityName) &&
                    !string.IsNullOrWhiteSpace(trainingSession.Location))
                {
                    if (isUpdate)
                    {
                        _trainingSessionController.UpdateTrainingSession(trainingSession);
                    }
                    else if (!isUpdate && isRemove == 1)
                    {
                        _trainingSessionController.RemoveTrainingSession(trainingSession);
                    }
                    else
                    {
                        _trainingSessionController.AddTrainingSessions(trainingSession);
                    }
                }
                else
                {
                    MessageBox.Show("All input fields are required");
                    return;
                }
            }
            #endregion
            #region "Add or remove | EquipmentLoan"
            else if (entity is EquipmentLoan equipmentLoan)
            {
                if (isRemove == 1)
                {
                    _equipmentLoanController.RemoveEquipmentLoan(equipmentLoan);
                }
                else
                {
                    _equipmentLoanController.AddEquipmentLoan(equipmentLoan);
                }
            }
            #endregion
            #region "Add or remove | Participation"
            else if (entity is Participation participation)
            {
                if (isRemove == 1)
                {
                    _participationController.RemoveParticipation(participation);
                }
                else
                {
                    _participationController.AddParticipation(participation);
                }
            }
            #endregion
            else
            {
                throw new InvalidOperationException("Unsupported entity type");
            }
        }
    }
}
