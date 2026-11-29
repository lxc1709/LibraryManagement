using System;
namespace LibraryManagement.Models
{
    public class Reader
    {
        public int ReaderId { get; set; }
        public string ReaderCode { get; set; }
        public string FullName { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
    }
}
