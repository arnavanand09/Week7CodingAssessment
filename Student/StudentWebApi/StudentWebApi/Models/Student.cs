using System.ComponentModel.DataAnnotations;

namespace StudentWebApi.Models
{
    public class Student
    {
        [Key]
        public int Rn { get; set; }
        public string Name { get; set; }
        public string Batch { get; set; }
        public int Marks { get; set; }
    }

}
