public class User
{
    public string Username { get; set; }
    public string Password { get; set; } // Plain text for demo, use hashing in production
    public string Role { get; set; } // "Admin" or "User"
}

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; }
}
