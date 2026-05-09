namespace LeaveManagmnetSystemNew.Models
{
    public class EmployeeOrganizationMaster
    {
        public int Employee_Organization_ID { get; set; }
        public int Employee_ID { get; set; }
        public int Designation_ID { get; set; }
        public int Reporting_To { get; set; }
        public bool Active { get; set; }
        public string Created_By { get; set; }
        public DateTime Created_Date { get; set; }
        public string Last_Modified_By { get; set; }
        public DateTime? Last_Modified_Date { get; set; }
    }
}