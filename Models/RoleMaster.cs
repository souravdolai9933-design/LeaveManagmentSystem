namespace LeaveManagmnetSystemNew.Models
{
    public class RoleMaster
    {
        public int Role_ID { get; set; }
        public string Role_Name { get; set; }
        public bool Active { get; set; }
        public string Created_By { get; set; }
        public DateTime Created_Date { get; set; }
        public string Last_Modified_By { get; set; }
        public DateTime? Last_Modified_Date { get; set; }
    }
}
