using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.EntityFrameworkCore;

namespace DevicesManagement.Models
{
    [Index(
        nameof(DeviceCode),
        Name = "UQ_Devices_DeviceCode",
        IsUnique = true)]
    public partial class Device
    {
        public const string InUseStatus = "In use";
        public const string BrokenStatus = "Broken";
        public const string UnderMaintenanceStatus = "Under maintenance";

        private const string ValidStatusPattern =
            "^(In use|Broken|Under maintenance)$";

        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Device name is required.")]
        [StringLength(
            100,
            ErrorMessage = "Device name cannot exceed 100 characters.")]
        [Display(Name = "Device Name")]
        public string DeviceName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Device code is required.")]
        [StringLength(
            50,
            ErrorMessage = "Device code cannot exceed 50 characters.")]
        [Display(Name = "Device Code")]
        public string DeviceCode { get; set; } = string.Empty;

        [Range(
            1,
            int.MaxValue,
            ErrorMessage = "Please select a device category.")]
        [Display(Name = "Device Category")]
        public int DeviceCategoryId { get; set; }

        [Required(ErrorMessage = "Device status is required.")]
        [StringLength(
            30,
            ErrorMessage = "Device status cannot exceed 30 characters.")]
        [RegularExpression(
            ValidStatusPattern,
            ErrorMessage = "Please select a valid device status.")]
        public string Status { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        [Display(Name = "Date of Entry")]
        public DateOnly DateOfEntry { get; set; }

        [ForeignKey(nameof(DeviceCategoryId))]
        [InverseProperty(nameof(DeviceCategory.Devices))]
        [ValidateNever]
        public virtual DeviceCategory DeviceCategory { get; set; } = null!;
    }
}