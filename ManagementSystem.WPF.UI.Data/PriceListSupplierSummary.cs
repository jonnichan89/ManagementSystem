using System;

namespace ManagementSystem.WPF.UI.Data;

public class PriceListSupplierSummary
{
    public string SupplierCode { get; set; } = string.Empty;
    public int ItemCount { get; set; }
    public DateTime LastModifiedAt { get; set; }
}