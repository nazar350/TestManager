namespace TestManager.Domain
{
    public class User
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public UserRole Role { get; private set; }

        public User() { }

        public User(string name, UserRole role)
        {
            Id = Guid.NewGuid();
            Name = name;
            Role = role;
        }

        public Guid GetId() => Id;
    }
}
