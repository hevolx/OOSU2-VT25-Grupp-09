using CommunityToolkit.Mvvm.ComponentModel;
using Entities.Model.Entities.Model;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Model
{
    public partial class Member : User
    {
        [Key]
        public int MemberId { get; set; }

        [ObservableProperty]
        [DataType(DataType.Date)]
        private DateTime dateOfBirth;

        [ObservableProperty]
        private string phoneNumber;

        [ObservableProperty]
        private string email;

        [ObservableProperty]
        private bool paymentStatus;

        [NotMapped] // Detta gör att egenskapen inte lagras i databasen
        public string FullName => $"{FirstName} {LastName}";
        public ICollection<Participation>? Participations { get; set; }
        public ICollection<EquipmentLoan>? EquipmentLoans { get; set; }

    }
}
