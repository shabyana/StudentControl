using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace StudentControl.Models
{
    public class Student
    {
        public int Id { get; set; }
        [DisplayName("ФИО студента")]
        [Required]
        public string Name { get; set; }
        [DisplayName("Количество баллов")]
        [Required]
        public int Score { get; set; }
    }
}
