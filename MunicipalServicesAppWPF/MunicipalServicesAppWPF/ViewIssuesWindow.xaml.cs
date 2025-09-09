using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace MunicipalServicesAppWPF
{
    public partial class ViewIssuesWindow : Window
    {
        public ViewIssuesWindow()
        {
            InitializeComponent();

            var issues = ReportIssuesRepository.GetAll()
                .Select(i => new
                {
                    i.Location,
                    i.Category,
                    i.Description,
                    AttachmentCount = i.Attachments?.Count ?? 0
                })
                .ToList();

            IssuesDataGrid.ItemsSource = issues;
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
