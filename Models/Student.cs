using System.ComponentModel.DataAnnotations;

namespace Codefirst.Models
{
    public class Student
    {
        [Key]
        public int id { get; set; }
        public string name { get; set; }
        public int age { get; set; }
        public string batch { get; set; }
        public string email { get; set; }

}
}
