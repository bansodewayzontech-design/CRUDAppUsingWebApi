using System.ComponentModel.DataAnnotations;

namespace CRUDAppUsingWebApi.Models
{
    public class Emp
    {       
            public int empId { get; set; }
        [Required]
        public string empName { get; set; }
        [Required]
        public int empAge { get; set; }
        [Required]
        public string empGender { get; set; }
        [Required]
        public DateTime doJ { get; set; }
        [Required]
        public string designation { get; set; }
        [Required]
        public int salary { get; set; }
    }
}
