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
    }
}
