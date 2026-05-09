namespace LeaveManagmnetSystemNew.Models
{
    public class EmployeeLogin
    {
        public int Employee_Login_ID { get; set; }
        public int Employee_ID { get; set; }
        public string Employee_Name { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public int Role_ID { get; set; }
        public bool Active { get; set; }
        public string Created_By { get; set; }
        public DateTime Created_Date { get; set; }
        public string Last_Modified_By { get; set; }
        public DateTime? Last_Modified_Date { get; set; }
    }

}
