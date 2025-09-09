using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Collections.Generic;

namespace CMCS
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            LoadSampleData();
        }

        private void LoadSampleData()
        {
            // Lecturer "My Claims"
            var myClaims = new List<Claim>
            {
                new Claim { ClaimID = 1, EmployeeID = "EMP1001", LecturerName = "You", Month = "January", Year = 2025, HoursWorked = 20, HourlyRate = 300, TotalAmount = 6000, Document = "Doc1.pdf", Status = "Pending" },
                new Claim { ClaimID = 2, EmployeeID = "EMP1001", LecturerName = "You", Month = "February", Year = 2025, HoursWorked = 25, HourlyRate = 300, TotalAmount = 7500, Document = "Doc2.pdf", Status = "Verified" }
            };

            // Programme Coordinator "Pending"
            var pendingClaims = new List<Claim>
            {
                new Claim { ClaimID = 3, EmployeeID = "EMP1002", LecturerName = "John Doe", Month = "March", Year = 2025, HoursWorked = 15, HourlyRate = 330, TotalAmount = 4950, Document = "Doc3.pdf", Status = "Pending" }
            };

            // Academic Manager "Ready"
            var verifiedClaims = new List<Claim>
            {
                new Claim { ClaimID = 4, EmployeeID = "EMP1003", LecturerName = "Jane Smith", Month = "April", Year = 2025, HoursWorked = 28, HourlyRate = 293, TotalAmount = 8200, Document = "Doc4.pdf", Status = "Verified" }
            };

            
        }
    }

    // Claim model
    public class Claim
    {
        public int ClaimID { get; set; }
        public string EmployeeID { get; set; }
        public string LecturerName { get; set; }
        public string Month { get; set; }
        public int Year { get; set; }
        public int HoursWorked { get; set; }
        public double HourlyRate { get; set; }
        public double TotalAmount { get; set; }
        public string Document { get; set; }
        public string Status { get; set; }
    }
}
