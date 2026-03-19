using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Windows.Input;
using Microsoft.Maui.Controls;

namespace EngageAI_Math.ViewModels;

public class MathChallengeViewModel : ObservableObject
{
    private const double TARGET_DISTANCE = 20;

    private string speed = string.Empty;
    public string Speed
    {
        get => speed;
        set => SetProperty(ref speed, value);
    }

    private string time = string.Empty;
    public string Time
    {
        get => time;
        set => SetProperty(ref time, value);
    }

    private string resultMessage = string.Empty;
    public string ResultMessage
    {
        get => resultMessage;
        set => SetProperty(ref resultMessage, value);
    }

    private string hintMessage = string.Empty;
    public string HintMessage
    {
        get => hintMessage;
        set => SetProperty(ref hintMessage, value);
    }

    private int xp = 0;
    public int XP
    {
        get => xp;
        set => SetProperty(ref xp, value);
    }

    public static int TotalXP { get; private set; }

    public double CalculatedDistance { get; private set; }

    public Action? SimulationRequested { get; set; }

    public ICommand RunSimulationCommand { get; }

    public MathChallengeViewModel()
    {
        RunSimulationCommand = new Command(RunSimulation);
    }

    public void RunSimulation()
    {
        // 1️⃣ Validate input
        if (!double.TryParse(Speed, out double s) || !double.TryParse(Time, out double t))
        {
            ResultMessage = "Enter valid numbers!";
            HintMessage = string.Empty;
            return;
        }

        // 2️⃣ Calculate distance
        CalculatedDistance = s * t;

        // 3️⃣ Check result against target
        if (Math.Abs(CalculatedDistance - TARGET_DISTANCE) < 0.0001)
        {
            ResultMessage = "Perfect! You reached the target 🎯";
            HintMessage = GetMotivationalMessage();
            XP += 10; // Add XP
        }
        else if (CalculatedDistance < TARGET_DISTANCE)
        {
            ResultMessage = "Too short! Try increasing speed or time ⬆️";
            HintMessage = GenerateHint(s, t, "increase");
            XP += 5; // Smaller XP for effort
        }
        else
        {
            ResultMessage = "Too far! Reduce speed or time ⬇️";
            HintMessage = GenerateHint(s, t, "decrease");
            XP += 5;
        }

        // 4️⃣ Update total XP for Rewards tab
        TotalXP += XP;

        // 5️⃣ Trigger animation in view
        SimulationRequested?.Invoke();
    }

    private string GetMotivationalMessage()
    {
        string[] messages = {
            "Keep going! You’re a Math Star 🌟",
            "Excellent! Try a harder challenge 🚀",
            "Math is fun! Can you beat your score?"
        };
        Random rnd = new Random();
        return messages[rnd.Next(messages.Length)];
    }

    private string GenerateHint(double s, double t, string action)
    {
        // Simple hint generator
        if (action == "increase")
            return $"Try increasing speed from {s} or time from {t}.";
        return $"Try decreasing speed from {s} or time from {t}.";
    }
}