using System.ComponentModel.DataAnnotations;

namespace Stock_Management.Models
{
    public class States
    {
        [Key]
        public int StateId { get; set; }

        public string StateName { get; set; }

    }
}
