namespace ManagementSystem.WPF.UI.Pages
{
    public partial class MstPriceListPage : Page, INavigationAware
    {
        public MstPriceListPage(MstPriceListViewModel viewModel)
        {
            InitializeComponent();

            VM = viewModel;
            DataContext = this;
        }

        [Required]
        public MstPriceListViewModel VM { get; }

        public Task OnNavigatedFromAsync() => Task.CompletedTask;

        public async Task OnNavigatedToAsync() => await VM.Initialize();
    }
}