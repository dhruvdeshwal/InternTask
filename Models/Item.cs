using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ItemManager.Models
{
    public class Item
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Item Name is required.")]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Range(0.01, (double)decimal.MaxValue, ErrorMessage = "Weight must be greater than zero.")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Weight { get; set; }

        public int? UserId { get; set; }

        public int? ParentId { get; set; }

        [ForeignKey("ParentId")]
        public Item? ParentItem { get; set; }

        public virtual ICollection<Item> ChildItems { get; set; } = new List<Item>();
    }
}
