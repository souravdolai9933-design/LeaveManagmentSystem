namespace LeaveManagmnetSystemNew.Models
{
    public class EmployeeMaster
    {
        public int Employee_ID { get; set; }
        public string Employee_Name { get; set; }
        public string Email_ID { get; set; }
        public string Phone { get; set; }
        public DateTime DOB { get; set; }
        public DateTime DOJ { get; set; }
        public bool Active { get; set; }
        public string Created_By { get; set; }
        public DateTime Created_Date { get; set; }
        public string Last_Modified_By { get; set; }
        public DateTime? Last_Modified_Date { get; set; }
    }

}
