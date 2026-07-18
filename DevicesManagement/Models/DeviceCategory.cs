using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.EntityFrameworkCore;

namespace DevicesManagement.Models
{
    [Index(
        nameof(CategoryName),
        Name = "UQ_DeviceCategories_CategoryName",
        IsUnique = true)]
    public partial class DeviceCategory
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Category name is required.")]
        [StringLength(
            100,
            ErrorMessage = "Category name cannot exceed 100 characters.")]
        [Display(Name = "Category Name")]
        public string CategoryName { get; set; } = string.Empty;

        [InverseProperty(nameof(Device.DeviceCategory))]
        [ValidateNever]
        public virtual ICollection<Device> Devices { get; set; } =
            new List<Device>();
    }
}