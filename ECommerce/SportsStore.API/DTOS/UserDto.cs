namespace SportsStore.API.DTOS
{
    public class UserDTO
    {
        public string DisplayName { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Token { get; set; }
    }
}
