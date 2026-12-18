namespace ManagementSystem.WPF.UI.Services
{
    public partial class ManagementApiClient
    {
        #region MstPriceList

        public async Task<ServiceActionResult> GetMstPriceListsAsync(CancellationToken cancellationToken = default)
        {
            SetHttpClientLanguage();

            ServiceActionResult actionResult;
            try
            {
                actionResult = await _http.GetFromJsonAsync<ServiceActionResult>("MstPriceList", _jsonOptions, cancellationToken) ?? new ServiceActionResult();
                if (actionResult.ActionIsSuccess)
                {
                    actionResult.ActionResult = JsonSerializer.Deserialize<MstPriceList[]>(
                        (actionResult.ActionResult ?? string.Empty).ToString() ?? string.Empty, _jsonOptions);
                }
            }
            catch (Exception ex)
            {
                actionResult = HttpFailure(ex);
            }
            return actionResult;
        }

        public async Task<ServiceActionResult> GetMstPriceListByIdAsync(int plId, CancellationToken cancellationToken = default)
        {
            SetHttpClientLanguage();

            ServiceActionResult actionResult;
            try
            {
                actionResult = await _http.GetFromJsonAsync<ServiceActionResult>($"MstPriceList/{plId}", cancellationToken) ?? new ServiceActionResult();
                if (actionResult.ActionIsSuccess)
                {
                    actionResult.ActionResult = JsonSerializer.Deserialize<MstPriceList>(
                        (actionResult.ActionResult ?? string.Empty).ToString() ?? string.Empty, _jsonOptions);
                }
            }
            catch (Exception ex)
            {
                actionResult = HttpFailure(ex);
            }
            return actionResult;
        }

        public async Task<ServiceActionResult> CreateMstPriceListAsync(MstPriceList priceList, CancellationToken cancellationToken = default)
        {
            if (priceList is null) throw new ArgumentNullException(nameof(priceList));
            SetHttpClientLanguage();

            var resp = await _http.PostAsJsonAsync("MstPriceList", priceList, _jsonOptions, cancellationToken);
            return await ReadServiceResultAsync(resp, cancellationToken);
        }

        public async Task<ServiceActionResult> UpdateMstPriceListAsync(MstPriceList priceList, CancellationToken cancellationToken = default)
        {
            if (priceList is null) throw new ArgumentNullException(nameof(priceList));
            SetHttpClientLanguage();

            var resp = await _http.PutAsJsonAsync($"MstPriceList/{priceList.PLId}", priceList, _jsonOptions, cancellationToken);
            return await ReadServiceResultAsync(resp, cancellationToken);
        }

        public async Task<ServiceActionResult> DeleteMstPriceListAsync(int plId, CancellationToken cancellationToken = default)
        {
            if (plId == 0) throw new ArgumentNullException(nameof(plId));
            SetHttpClientLanguage();

            ServiceActionResult actionResult;
            try
            {
                actionResult = await _http.DeleteFromJsonAsync<ServiceActionResult>($"MstPriceList/{plId}", cancellationToken) ?? new ServiceActionResult();
                if (actionResult.ActionIsSuccess)
                    actionResult.ActionResult = bool.Parse(actionResult.ActionResult!.ToString()!);
            }
            catch (Exception ex)
            {
                actionResult = HttpFailure(ex);
            }
            return actionResult;
        }

        private static ServiceActionResult HttpFailure(Exception ex) => new ServiceActionResult
        {
            ActionIsSuccess = false,
            ErrorMessage = string.Format(
                TranslationSource.Instance["HttpClientFailedToReadResponse"] ?? "{0}",
                Environment.NewLine + ExceptionHelper.GetErrorMessage(ex, true))
        };

        private async Task<ServiceActionResult> ReadServiceResultAsync(HttpResponseMessage resp, CancellationToken cancellationToken)
        {
            if (!resp.IsSuccessStatusCode)
                throw new Exception(await resp.Content.ReadAsStringAsync(cancellationToken));

            return await resp.Content.ReadFromJsonAsync<ServiceActionResult>(_jsonOptions, cancellationToken)
                ?? throw new Exception(string.Format(
                    TranslationSource.Instance["HttpClientFailedToReadResponse"] ?? "{0}", string.Empty));
        }

        #endregion
    }
}