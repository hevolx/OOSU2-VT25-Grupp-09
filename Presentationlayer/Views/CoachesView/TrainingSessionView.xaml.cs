using Entities;
using System.Windows;

namespace Presentationlayer.Views.CoachesView
{
    /// <summary>
    /// Interaction logic for TrainingSessionView.xaml
    /// </summary>
    public partial class TrainingSessionView : Window
    {
        public TrainingSessionView(TrainingSession selectedTrainingSession)
        {
            InitializeComponent();
            DataContext = selectedTrainingSession;
        }

        private void AddParticipant_Click(object sender, RoutedEventArgs e)
        {

        }

        private void RemoveParticipant_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
