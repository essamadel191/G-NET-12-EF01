namespace G_NET_12_EF01.Entities
{
    public class Author
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string EmailAddress { get; set; }
        public string? Bio { get; set; }
        public DateOnly DateOfBirth { get; set; }

        public ICollection<Book> Books { get; set; } = [];
    }
}
