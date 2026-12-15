namespace Demo2.Models
{
    public class User
    {
        public string Login { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string Patronymic { get; set; }
        public Role Role { get; set; }

        public string FullName
        {
            get { return string.Format("{0} {1} {2}", LastName, FirstName, Patronymic).Trim(); }
        }
    }
}
