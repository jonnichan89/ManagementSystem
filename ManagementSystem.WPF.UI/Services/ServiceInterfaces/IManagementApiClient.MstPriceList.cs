namespace ManagementSystem.WPF.UI.Services.ServiceInterfaces
{
    public partial interface IManagementApiClient
    {
        Task<ServiceActionResult> GetMstPriceListsAsync(CancellationToken cancellationToken = default);
        Task<ServiceActionResult> GetMstPriceListByIdAsync(int plId, CancellationToken cancellationToken = default);
        Task<ServiceActionResult> CreateMstPriceListAsync(MstPriceList priceList, CancellationToken cancellationToken = default);
        Task<ServiceActionResult> UpdateMstPriceListAsync(MstPriceList priceList, CancellationToken cancellationToken = default);
        Task<ServiceActionResult> DeleteMstPriceListAsync(int plId, CancellationToken cancellationToken = default);
    }
}