using ManagementSystem.WPF.UI.Services.ServiceInterfaces;
using ManagementSystem.WPF.UI.ViewModels.ToInherit;

namespace ManagementSystem.WPF.UI.ViewModels;

public partial class MstPriceListDetailViewModel : DetailViewModel
{
    private readonly IManagementApiClient _apiClient;
    private readonly IContentDialogService _contentDialogService;
    private readonly IViewInteractionService _viewInteractionService;
    private DetailViewModelDoAction _promptAction;

    [ObservableProperty]
    private string _detailTitle = string.Empty;

    [ObservableProperty]
    private MstPriceList _data = new();

    public MstPriceListDetailViewModel(
        IManagementApiClient apiClient,
        IContentDialogService contentDialogService,
        IViewInteractionService viewInteractionService)
    {
        _apiClient = apiClient;
        _contentDialogService = contentDialogService;
        _viewInteractionService = viewInteractionService;
        _viewInteractionService.PromptFeedback += OnPromptFeedback;
    }

    public override async Task InitializeAsync(DetailAction action, object pk)
    {
        _action = action;

        switch (action)
        {
            case DetailAction.Add:
                DetailTitle = string.Format(TranslationSource.Instance["detailTitleAdd"] ?? string.Empty, TranslationSource.Instance["mwMstPriceList"]);
                Data = new MstPriceList { PLDate = DateTime.Today, CreatedBy = "", ModifiedBy = "" };
                break;

            case DetailAction.Edit:
                DetailTitle = string.Format(TranslationSource.Instance["detailTitleEdit"] ?? string.Empty, TranslationSource.Instance["mwMstPriceList"]);
                var sar = await _apiClient.GetMstPriceListByIdAsync((int)pk);
                if (sar.ActionIsSuccess)
                    Data = (MstPriceList)sar.ActionResult!;
                break;
        }
    }

    public override void TrySavePrimary()
    {
        _promptAction = DetailViewModelDoAction.SavePrimary;

        var missing = new List<string>();
        if (string.IsNullOrWhiteSpace(Data.SupplierCode)) missing.Add(TranslationSource.Instance["propSupplierCode"] ?? string.Empty);
        if (string.IsNullOrWhiteSpace(Data.PLCode)) missing.Add(TranslationSource.Instance["propPLCode"] ?? string.Empty);
        if (string.IsNullOrWhiteSpace(Data.PLName)) missing.Add(TranslationSource.Instance["propPLName"] ?? string.Empty);

        if (missing.Count > 0)
        {
            var message = string.Join(Environment.NewLine,
                missing.Select(f => string.Format(TranslationSource.Instance["messageFieldIsRequired"] ?? string.Empty, f)));

            _viewInteractionService.Prompt(PromptUsedFor.MessageAlert,
                string.Format(TranslationSource.Instance["messageTitleCouldNotSave"] ?? string.Empty, DetailTitle),
                message);
        }
        else
        {
            _viewInteractionService.Prompt(PromptUsedFor.QuestionBeforeSaveDetail,
                string.Format(TranslationSource.Instance["messageTitleQuestionBeforeSaveDetail"] ?? string.Empty, DetailTitle),
                string.Format(TranslationSource.Instance["messageQuestionBeforeSaveDetail"] ?? string.Empty, DetailTitle));
        }
    }

    public override async Task<bool> SavePrimaryAsync()
    {
        try
        {
            var result = _action == DetailAction.Add
                ? await _apiClient.CreateMstPriceListAsync(Data)
                : await _apiClient.UpdateMstPriceListAsync(Data);

            if (!result.ActionIsSuccess)
            {
                var message = string.Empty;
                foreach (var mv in result.ModelValidations ?? new List<ModelValidation>())
                {
                    if (mv.ErrorType == ModelValidationType.FieldIsRequired)
                        message += Environment.NewLine + string.Format(TranslationSource.Instance["messageFieldIsRequired"] ?? string.Empty, TranslationSource.Instance["prop" + mv.PropertyName]);
                    else if (mv.ErrorType == ModelValidationType.PKAlreadyExists)
                        message += Environment.NewLine + string.Format(TranslationSource.Instance["messagePKAlreadyExists"] ?? string.Empty, Data.PLCode);
                }
                if (!string.IsNullOrWhiteSpace(result.ErrorMessage))
                    message += Environment.NewLine + string.Format(TranslationSource.Instance["messageTechnicalError"] ?? string.Empty, Environment.NewLine + result.ErrorMessage);

                _viewInteractionService.Prompt(PromptUsedFor.MessageDetailSaveFailed,
                    string.Format(TranslationSource.Instance["messageTitleSaveFailed"] ?? string.Empty, DetailTitle), message);
            }
            else
            {
                _promptAction = DetailViewModelDoAction.SavePrimarySuccess;
                _viewInteractionService.Prompt(PromptUsedFor.MessageDetailSaveSuccess,
                    string.Format(TranslationSource.Instance["messageTitleSaveSucceed"] ?? string.Empty, DetailTitle),
                    string.Format(TranslationSource.Instance["messageSaveDetailSucceed"] ?? string.Empty, DetailTitle));
            }
        }
        catch (Exception ex)
        {
            _viewInteractionService.Prompt(PromptUsedFor.MessageDetailSaveFailed,
                string.Format(TranslationSource.Instance["messageTitleSaveFailed"] ?? string.Empty, DetailTitle),
                string.Format(TranslationSource.Instance["messageSaveDetailFailed"] ?? string.Empty, DetailTitle, ExceptionHelper.GetErrorMessage(ex, true)));
        }
        return true;
    }

    private async void OnPromptFeedback(object? sender, EventArgs e)
    {
        switch (_promptAction)
        {
            case DetailViewModelDoAction.SavePrimary when e is MyContentDialogButtonClickEventArgs args && args.Button == ContentDialogButton.Primary:
                await SavePrimaryAsync();
                break;

            case DetailViewModelDoAction.SavePrimarySuccess:
                _viewInteractionService.Close(ContentDialogResult.Primary);
                break;
        }
    }

    public override void TrySaveSecondary() => throw new NotImplementedException();
    public override void TryClose() => _viewInteractionService.Close(ContentDialogResult.None);

    public override void Dispose()
    {
        _viewInteractionService.PromptFeedback -= OnPromptFeedback;
        base.Dispose();
    }
}