using System.ComponentModel.DataAnnotations;

namespace ItemManager.Models
{
    public class ProcessViewModel
    {
        public int ParentId { get; set; }
        
        public string ParentName { get; set; } = string.Empty;
        
        public decimal ParentWeight { get; set; }

        public List<ChildItemDto> Children { get; set; } = new List<ChildItemDto>();
    }

    public class ChildItemDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Range(0.01, (double)decimal.MaxValue, ErrorMessage = "Weight must be greater than zero.")]
        public decimal Weight { get; set; }
    }
}
