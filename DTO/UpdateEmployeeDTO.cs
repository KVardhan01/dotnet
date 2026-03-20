namespace Token.DTO
{
    public class UpdateEmployeeDTO
    {
        public int Id { get; set; }
        public string Role { get; set; }
        public string EmployeeUserName { get; set; }
        public int ManagerId { get; set; }

    }
}
