namespace LeaveManagmnetSystemNew.Models
{
    public class LeaveTypeMaster
    {
        public int LeaveType_ID { get; set; }
        public string LeaveType_Name { get; set; }
        public string LeaveType_Short_Name { get; set; }
        public bool Active { get; set; }
        public string Created_By { get; set; }
        public DateTime Created_Date { get; set; }
        public string Last_Modified_By { get; set; }
        public DateTime? Last_Modified_Date { get; set; }
    }
}