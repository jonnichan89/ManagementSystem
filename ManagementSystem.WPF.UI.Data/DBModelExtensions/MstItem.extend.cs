

namespace ManagementSystem.WPF.UI.Data.DBModels;

public partial class MstItem
{
    #region Search
    public string SearchKey { get { return ItemCode + ItemName; } }

    public bool PutSearchToTop
    {
        set
        {
            Askterisk = (value ? "*" : "");
        }
    }

    public string Askterisk { get; private set; } = "";

    #endregion

    private string _SupplierName = ""!;
    private string _ImagePathToUpload = ""!;

    public string ImagePathToUpload
    {
        get
        {
            return _ImagePathToUpload;
        }
        set
        {
            _ImagePathToUpload = value;
            OnPropertyChanged("ImagePathToUpload");
        }
    }

    public string SupplierName
    {
        get
        {
            return _SupplierName;
        }
        set
        {
            _SupplierName = value;
            OnPropertyChanged("SupplierName");
        }
    }

    public CurrencyIdEnum MaterialCurrencyIdEnumValue
    {
        get
        {
            switch (MaterialCurrencyId)
            {
                case "IDR":
                    return CurrencyIdEnum.IDR;
                case "CNY":
                    return CurrencyIdEnum.CNY;
                case "USD":
                    return CurrencyIdEnum.USD;
                default:
                    return CurrencyIdEnum.IDR;
            }
        }
        set
        {
            MaterialCurrencyId = value.ToString();
            OnPropertyChanged(nameof(MaterialCurrencyIdEnumValue));
        }
    }

    public int MaterialRounding
    {
        get
        {
            switch (_MaterialCurrencyId)
            {
                case "IDR":
                    return 0;
                case "CNY":
                    return 2;
                case "USD":
                    return 2;
                default:
                    return 0;
            }
        }
    }

    public List<ItemCalc> ItemCalcs { get; set; } = null;
}
