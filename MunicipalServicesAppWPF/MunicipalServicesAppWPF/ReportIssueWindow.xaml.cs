using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace MunicipalServicesAppWPF
{
    public partial class ReportIssueWindow : Window
    {
        public ReportIssueWindow()
        {
            InitializeComponent();

            UpdateProgress();
        }

        private void BtnSubmit_Click(object sender, RoutedEventArgs e)
        {

            if (string.IsNullOrWhiteSpace(TxtLocation.Text) ||
                CbCategory.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(TxtDescription.Text) ||
                LstAttachments.Items.Count == 0)
            {
                MessageBox.Show("Please fill in all required fields and add at least one attachment.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Issue newIssue = new Issue
            {
                Location = TxtLocation.Text,
                Category = (CbCategory.SelectedItem as ComboBoxItem)?.Content.ToString(),
                Description = TxtDescription.Text,
                Attachments = LstAttachments.Items.Cast<string>().ToList(),
                DateReported = DateTime.Now
            };

            ReportIssuesRepository.Add(newIssue);

            MessageBox.Show("Issue submitted successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);

            TxtLocation.Clear();
            TxtDescription.Clear();
            CbCategory.SelectedIndex = -1;
            LstAttachments.Items.Clear();
            Progress.Value = 0;
            LblEngagement.Text = "Tips will appear here...";

            this.Close();
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void BtnAttach_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new Microsoft.Win32.OpenFileDialog();
            if (dlg.ShowDialog() == true)
            {
                LstAttachments.Items.Add(dlg.FileName);
                UpdateProgress();
            }
        }

        private void UpdateProgress()
        {
            int totalSteps = 4; 
            int completed = 0;

            if (!string.IsNullOrWhiteSpace(TxtLocation.Text)) completed++;
            if (CbCategory.SelectedIndex != -1) completed++;
            if (!string.IsNullOrWhiteSpace(TxtDescription.Text)) completed++;
            if (LstAttachments.Items.Count > 0) completed++;

            Progress.Value = (completed / (double)totalSteps) * 100;

            if (Progress.Value < 25)
                LblEngagement.Text = "Start by filling the location...";
            else if (Progress.Value < 50)
                LblEngagement.Text = "Good! Select the category...";
            else if (Progress.Value < 75)
                LblEngagement.Text = "Almost there! Describe the issue...";
            else if (Progress.Value < 100)
                LblEngagement.Text = "Add an attachment to complete your report!";
            else
                LblEngagement.Text = "Form complete! Ready to submit.";
        }

        private void TxtLocation_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateProgress();
        }

        private void CbCategory_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateProgress();
        }

        private void TxtDescription_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateProgress();
        }
    }
}
