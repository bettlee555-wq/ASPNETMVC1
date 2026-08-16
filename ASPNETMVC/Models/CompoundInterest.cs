using System.ComponentModel.DataAnnotations;

namespace ASPNETMVC.Models
{
    public class CompoundInterest
    {
        [Required]
        [Range(0.01, double.MaxValue)]
        public double Principal { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public double Rate { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public double Time { get; set; }

        [Required]
        [Range(1, 365)]
        public int Frequency { get; set; }
    }
}