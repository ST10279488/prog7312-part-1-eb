using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace MunicipalServicesAppWPF
{
    public static class ReportIssuesRepository
    {
        private static List<Issue> _issues = new List<Issue>();

        public static void Add(Issue issue)
        {
            _issues.Add(issue);
        }

        public static List<Issue> GetAll()
        {
            return _issues;
        }
    }
}
