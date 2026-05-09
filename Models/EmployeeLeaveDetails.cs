namespace LeaveManagmnetSystemNew.Models
{
    public class EmployeeLeaveDetails
    {
        public int Employee_Leave_Details_ID { get; set; }
        public int Employee_ID { get; set; }
        public int Leave_Type_ID { get; set; }
        public DateTime From_Date { get; set; }
        public DateTime To_Date { get; set; }
        public decimal No_Of_Days { get; set; }
        public bool IsApproved { get; set; }
        public DateTime? Approved_Date { get; set; }
        public bool IsRejected { get; set; }
        public DateTime? Rejected_Date { get; set; }
        public bool Active { get; set; }
        public string Created_By { get; set; }
        public DateTime Created_Date { get; set; }
        public string Last_Modified_By { get; set; }
        public DateTime? Last_Modified_Date { get; set; }
    }
}
