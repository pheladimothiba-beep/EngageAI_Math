using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using EngageAI_Math.Models;
using System.Linq;

namespace EngageAI_Math.ViewModels;

public partial class RewardsViewModel : ObservableObject
{
    private int xp;
    public int XP
    {
        get => xp;
        set => SetProperty(ref xp, value);
    }

    public ObservableCollection<string> Badges { get; } = new();

    public void UpdateRewards(int newXp)
    {
        XP = newXp;

        using var db = new EngageAIContext();
        db.Database.EnsureCreated();

        var progress = db.Progress.FirstOrDefault() ?? new UserProgress();
        progress.XP = XP;

        if (progress.Id == 0) db.Progress.Add(progress);

        db.SaveChanges();

        // Update badges
        Badges.Clear();
        if (XP >= 10) Badges.Add("Beginner 🟢");
        if (XP >= 30) Badges.Add("Rising Star 🟡");
        if (XP >= 60) Badges.Add("Math Master 🔵");
    }
}
