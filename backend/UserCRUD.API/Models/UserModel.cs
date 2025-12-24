namespace UserCRUD.API.Models
{
    public class UserModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        // For security, don't send password hash to client.
        public string Password { get; set; }    // plain password from client (only for create/update)
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
