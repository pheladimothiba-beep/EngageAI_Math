using EngageAI_Math.ViewModels;

namespace EngageAI_Math.Views;

public partial class MathChallengePage : ContentPage
{
    private MathChallengeViewModel? vm;

    public MathChallengePage()
    {
        InitializeComponent();
        // If no BindingContext provided (no DI), create a view model instance so XAML bindings work
        if (BindingContext is null)
            BindingContext = new MathChallengeViewModel();

        SetViewModelFromBindingContext();
        this.BindingContextChanged += (_, _) => SetViewModelFromBindingContext();
    }

    private void SetViewModelFromBindingContext()
    {
        vm = BindingContext as MathChallengeViewModel;
        if (vm is not null)
            vm.SimulationRequested = RunAnimation;
    }

    private async void RunAnimation()
    {
        if (vm is null)
            return;

        CarImage.TranslationX = 0;

        double distance = vm.CalculatedDistance;

        // Visual scale: 20 meters = 300 pixels
        double targetX = (distance / 20) * 300;

        await CarImage.TranslateTo(targetX, 0, 1500, Easing.Linear);
    }
}
