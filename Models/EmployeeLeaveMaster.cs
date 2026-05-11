namespace LeaveManagmnetSystemNew.Models
{
    public class EmployeeLeaveMaster
    {
        public int Employee_Leave_Master_ID { get; set; }
        public int Employee_ID { get; set; }
        public int Leave_Type_ID { get; set; }
        public decimal Opening_Bal { get; set; }
        public decimal Availed_Bal { get; set; }
        public decimal Closing_Bal { get; set; }
        public int For_Year { get; set; }
        public bool Active { get; set; }
        public string Created_By { get; set; }
        public DateTime Created_Date { get; set; }
        public string Last_Modified_By { get; set; }
        public DateTime? Last_Modified_Date { get; set; }

    }
}