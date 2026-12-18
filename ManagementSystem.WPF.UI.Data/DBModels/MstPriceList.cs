using CommunityToolkit.Mvvm.ComponentModel;
using System;

namespace ManagementSystem.WPF.UI.Data.DBModels;

public partial class MstPriceList : ObservableObject
{
    private int _PLId;
    public int PLId { get => _PLId; set => SetProperty(ref _PLId, value); }

    private string _SupplierCode = string.Empty;
    public string SupplierCode { get => _SupplierCode; set => SetProperty(ref _SupplierCode, value); }

    private DateTime _PLDate;
    public DateTime PLDate { get => _PLDate; set => SetProperty(ref _PLDate, value); }

    private string _PLCode = string.Empty;
    public string PLCode { get => _PLCode; set => SetProperty(ref _PLCode, value); }

    private string _PLName = string.Empty;
    public string PLName { get => _PLName; set => SetProperty(ref _PLName, value); }

    private string _PLDescription = string.Empty;
    public string PLDescription { get => _PLDescription; set => SetProperty(ref _PLDescription, value); }

    private string _Colour = string.Empty;
    public string Colour { get => _Colour; set => SetProperty(ref _Colour, value); }

    private string _ImagePath = string.Empty;
    public string ImagePath { get => _ImagePath; set => SetProperty(ref _ImagePath, value); }

    private int _ImageFileSize;
    public int ImageFileSize { get => _ImageFileSize; set => SetProperty(ref _ImageFileSize, value); }

    private decimal _RateRMB;
    public decimal RateRMB { get => _RateRMB; set => SetProperty(ref _RateRMB, value); }

    private decimal _RateUSD;
    public decimal RateUSD { get => _RateUSD; set => SetProperty(ref _RateUSD, value); }

    private decimal _ModalIDR;
    public decimal ModalIDR { get => _ModalIDR; set => SetProperty(ref _ModalIDR, value); }

    private decimal _UPPriceIDR;
    public decimal UPPriceIDR { get => _UPPriceIDR; set => SetProperty(ref _UPPriceIDR, value); }

    private decimal _ShippingCostIDR;
    public decimal ShippingCostIDR { get => _ShippingCostIDR; set => SetProperty(ref _ShippingCostIDR, value); }

    private decimal _SellPriceIDR;
    public decimal SellPriceIDR { get => _SellPriceIDR; set => SetProperty(ref _SellPriceIDR, value); }

    private decimal _DiscountPercentage;
    public decimal DiscountPercentage { get => _DiscountPercentage; set => SetProperty(ref _DiscountPercentage, value); }

    private decimal _DiscountIDR;
    public decimal DiscountIDR { get => _DiscountIDR; set => SetProperty(ref _DiscountIDR, value); }

    private DateTime _CreatedAt;
    public DateTime CreatedAt { get => _CreatedAt; set => SetProperty(ref _CreatedAt, value); }

    private string _CreatedBy = string.Empty;
    public string CreatedBy { get => _CreatedBy; set => SetProperty(ref _CreatedBy, value); }

    private DateTime _ModifiedAt;
    public DateTime ModifiedAt { get => _ModifiedAt; set => SetProperty(ref _ModifiedAt, value); }

    private string _ModifiedBy = string.Empty;
    public string ModifiedBy { get => _ModifiedBy; set => SetProperty(ref _ModifiedBy, value); }
}