// Models/Shipment.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryManagementSystem.Models
{
    public class Shipment
    {
        [Key]
        [Column("shipment_id")]
        public int ShipmentId { get; set; }

        [Column("order_id")]
        [Display(Name = "Order")]
        public int OrderId { get; set; }

        [Column("warehouse_id")]
        [Display(Name = "Warehouse")]
        public int WarehouseId { get; set; }

        [Required]
        [Column("shipment_date")]
        [Display(Name = "Shipment Date")]
        [DataType(DataType.Date)]
        public DateTime ShipmentDate { get; set; }

        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "Pending";

        // Navigation Properties
        [ForeignKey("OrderId")]
        public virtual Order Order { get; set; } = null!;

        [ForeignKey("WarehouseId")]
        public virtual Warehouse Warehouse { get; set; } = null!;
    }
}
