using ManagementSystem.WPF.UI.Data;
using ManagementSystem.WPF.UI.Services.ServiceInterfaces;
using ManagementSystem.WPF.UI.ViewModels.ToInherit;

namespace ManagementSystem.WPF.UI.ViewModels;

public partial class MstPriceListViewModel : BaseViewModel
{
    private readonly IManagementApiClient _apiClient;
    private readonly IContentDialogService _contentDialogService;
    private string _title = string.Empty;
    private MstPriceList[] _allItems = Array.Empty<MstPriceList>();

    [ObservableProperty]
    private ObservableCollection<PriceListSupplierSummary> _supplierSummaries = new();

    [ObservableProperty]
    private ObservableCollection<MstPriceList> _priceListItems = new();

    [ObservableProperty]
    private PriceListSupplierSummary? _selectedSupplier;

    [ObservableProperty]
    private MstPriceList? _selectedItem;

    public MstPriceListViewModel(IManagementApiClient apiClient, IContentDialogService contentDialogService)
    {
        _apiClient = apiClient;
        _contentDialogService = contentDialogService;
    }

    public async Task Initialize()
    {
        _title = TranslationSource.Instance["mwMstPriceList"] ?? "Price List";
        await LoadAsync();
    }

    partial void OnSelectedSupplierChanged(PriceListSupplierSummary? value) => ApplySupplierFilter();

    [RelayCommand]
    private async Task Refresh() => await LoadAsync();

    private async Task LoadAsync()
    {
        var sar = await _apiClient.GetMstPriceListsAsync();
        if (!sar.ActionIsSuccess)
        {
            await ShowAlertAsync(sar.ErrorMessage);
            return;
        }

        _allItems = (MstPriceList[])sar.ActionResult!;
        var previousCode = SelectedSupplier?.SupplierCode;

        SupplierSummaries = new ObservableCollection<PriceListSupplierSummary>(
            _allItems
                .GroupBy(p => p.SupplierCode)
                .Select(g => new PriceListSupplierSummary
                {
                    SupplierCode = g.Key,
                    ItemCount = g.Count(),
                    LastModifiedAt = g.Max(p => p.ModifiedAt)
                })
                .OrderBy(s => s.SupplierCode));

        SelectedSupplier = SupplierSummaries.FirstOrDefault(s => s.SupplierCode == previousCode)
                           ?? SupplierSummaries.FirstOrDefault();
        ApplySupplierFilter();
    }

    private void ApplySupplierFilter()
    {
        var code = SelectedSupplier?.SupplierCode;

        PriceListItems = new ObservableCollection<MstPriceList>(
            code == null
                ? Enumerable.Empty<MstPriceList>()
                : _allItems.Where(p => p.SupplierCode == code).OrderBy(p => p.PLCode));

        SelectedItem = PriceListItems.FirstOrDefault();
    }

    [RelayCommand]
    private async Task Add() => await OpenDetailAsync(DetailAction.Add, 0);

    [RelayCommand]
    private async Task Edit()
    {
        var item = SelectedItem;
        if (item == null)
        {
            await ShowAlertAsync(string.Format(TranslationSource.Instance["messageSeletedDataNullWhenEdit"] ?? string.Empty, _title));
            return;
        }
        await OpenDetailAsync(DetailAction.Edit, item.PLId);
    }

    [RelayCommand]
    private async Task Delete()
    {
        var item = SelectedItem;
        if (item == null)
        {
            await ShowAlertAsync(string.Format(TranslationSource.Instance["messageSeletedDataNullWhenDelete"] ?? string.Empty, _title));
            return;
        }

        var answer = await _contentDialogService.ShowSimpleDialogAsync(new SimpleContentDialogCreateOptions
        {
            Title = string.Format(TranslationSource.Instance["messageTitleQuestionBeforeDelete"] ?? string.Empty, _title),
            Content = string.Format(TranslationSource.Instance["messageQuestionBeforeDelete"] ?? string.Empty, $"{_title} {item.PLCode}"),
            PrimaryButtonText = TranslationSource.Instance["dialogButtonYes"] ?? string.Empty,
            CloseButtonText = TranslationSource.Instance["dialogButtonNo"] ?? string.Empty
        });
        if (answer != ContentDialogResult.Primary) return;

        var sar = await _apiClient.DeleteMstPriceListAsync(item.PLId);
        if (sar.ActionIsSuccess)
            await LoadAsync();
        else
            await ShowAlertAsync(sar.ErrorMessage);
    }

    private async Task OpenDetailAsync(DetailAction action, int plId)
    {
        var detailPage = new MstPriceListDetailPage(_apiClient, _contentDialogService);
        await detailPage.InitializeAsync(action, plId);

        detailPage.Frame = new Frame { NavigationUIVisibility = NavigationUIVisibility.Hidden };
        detailPage.Frame.Navigate(detailPage);

        var dialog = new DetailContentDialog(detailPage.VM)
        {
            Content = detailPage.Frame,
            Title = string.Format(
                TranslationSource.Instance[action == DetailAction.Add ? "detailTitleAdd" : "detailTitleEdit"] ?? string.Empty,
                _title),
            CloseButtonText = TranslationSource.Instance["dialogButtonCancel"] ?? string.Empty,
            PrimaryButtonText = TranslationSource.Instance["dialogButtonSave"] ?? string.Empty
        };

        var result = await _contentDialogService.ShowAsync(dialog, CancellationToken.None);
        if (result == ContentDialogResult.Primary)
            await LoadAsync();

        detailPage.Dispose();
    }

    private Task ShowAlertAsync(string? message) =>
        _contentDialogService.ShowAlertAsync(_title, message ?? string.Empty,
            TranslationSource.Instance["dialogButtonOK"] ?? string.Empty);
}