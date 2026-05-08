using System.ComponentModel.DataAnnotations;

namespace Stock_Management.Models
{
    public class Cities
    {
        [Key]
        public int CityId { get; set; }

        public string CityName {  get; set; }
        public int StateId { get; set; }
    }
}
