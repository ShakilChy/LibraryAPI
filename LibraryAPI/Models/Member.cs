namespace LibraryAPI.Models
{
    public class Member
    {
        public int MemberId { get; set; }

        public int UserId { get; set; }

        public string Phone { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public DateTime MembershipDate { get; set; } = DateTime.Now;
    }
}
