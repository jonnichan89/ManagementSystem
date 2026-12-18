using System;

namespace ManagementSystem.Data.Models;

[Table("MstPriceList")]
public partial class MstPriceList
{
    [Key]
    public int PLId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string SupplierCode { get; set; } = string.Empty;

    [Column(TypeName = "datetime")]
    public DateTime PLDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string PLCode { get; set; } = string.Empty;

    [StringLength(500)]
    [Unicode(false)]
    public string PLName { get; set; } = string.Empty;

    [StringLength(1000)]
    [Unicode(false)]
    public string PLDescription { get; set; } = string.Empty;

    [StringLength(50)]
    [Unicode(false)]
    public string Colour { get; set; } = string.Empty;

    [StringLength(500)]
    [Unicode(false)]
    public string ImagePath { get; set; } = string.Empty;

    public int ImageFileSize { get; set; }

    [Column(TypeName = "money")]
    public decimal RateRMB { get; set; }

    [Column(TypeName = "money")]
    public decimal RateUSD { get; set; }

    [Column(TypeName = "money")]
    public decimal ModalIDR { get; set; }

    [Column(TypeName = "money")]
    public decimal UPPriceIDR { get; set; }

    [Column(TypeName = "money")]
    public decimal ShippingCostIDR { get; set; }

    [Column(TypeName = "money")]
    public decimal SellPriceIDR { get; set; }

    [Column(TypeName = "money")]
    public decimal DiscountPercentage { get; set; }

    [Column(TypeName = "money")]
    public decimal DiscountIDR { get; set; }

    [Column(TypeName = "smalldatetime")]
    public DateTime CreatedAt { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string CreatedBy { get; set; } = string.Empty;

    [Column(TypeName = "smalldatetime")]
    public DateTime ModifiedAt { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string ModifiedBy { get; set; } = string.Empty;
}