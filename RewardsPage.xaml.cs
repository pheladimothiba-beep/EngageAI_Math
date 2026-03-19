namespace EngageAI_Math.Views;

public partial class RewardsPage : ContentPage
{
    private ViewModels.RewardsViewModel? vm;

    public RewardsPage()
    {
        InitializeComponent();

        vm = BindingContext as ViewModels.RewardsViewModel;

        if (vm is not null)
            vm.UpdateRewards(ViewModels.MathChallengeViewModel.TotalXP);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        vm = BindingContext as ViewModels.RewardsViewModel;
        if (vm is not null)
            vm.UpdateRewards(ViewModels.MathChallengeViewModel.TotalXP);

        using var db = new EngageAIContext();
        db.Database.EnsureCreated();
        var progress = db.Progress.FirstOrDefault();
        if (progress != null && vm is not null)
            vm.UpdateRewards(progress.XP);
    }
}
