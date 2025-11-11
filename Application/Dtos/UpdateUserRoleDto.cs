namespace Application.Dtos
{
    public class UpdateUserRoleDto
    {
        public int UserId { get; set; }
        public string NewRole { get; set; } = string.Empty;
    }
}
