namespace CoachPresentation.Services
{
    public interface IMessageService
    {
        void ShowSuccessMessage(string message);
        void ShowErrorMessage(string message);
        void AddUser(string message);
    }
}
