namespace OneSchool.Models
{
    public class LoginResponse
    {
        public string? Token { get; set; }
        public int Status { get; set; }
        public string? Message { get; set; }
        public int UserID { get; set; }
        public string? FullName { get; set; }
        public int CompanyID { get; set; }
        public string? CompanyName { get; set; }
        public string? CompanyCode { get; set; }
        public string? UserLoginID { get; set; }
        public int RoleID { get; set; }
        public string? RoleName { get; set; }
        public string? LastLoginDate { get; set; }
        public string? IPAddress { get; set; }
    }
}
