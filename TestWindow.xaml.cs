using System.Windows;

namespace FeaturePopup
{
    public partial class TestWindow : Window
    {
        public TestWindow()
        {
            InitializeComponent();
            LoadFeatures();
        }

        private void LoadFeatures()
        {
            FeatureList.Items.Add(".NET 8 New Performance Improvements");
            FeatureList.Items.Add("Primary Constructors for C# Classes");
            FeatureList.Items.Add("Collection Expressions");
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
