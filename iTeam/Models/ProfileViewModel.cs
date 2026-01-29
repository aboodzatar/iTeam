namespace iTeam.Models
{
    public class ProfileViewModel
    {
        public string FullName { get; set; }
        public string Username { get; set; }
        public string? Major { get; set; }
        public string? Skills { get; set; }

        public List<ITFactoryRequest> MyRequests { get; set; } = new List<ITFactoryRequest>();

    }
}
