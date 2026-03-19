using CommunityToolkit.Mvvm.ComponentModel;
using EngageAI_Math.Models;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Microsoft.Maui.Controls;

namespace EngageAI_Math.ViewModels;

public partial class ConceptViewModel : ObservableObject
{
    [ObservableProperty]
    private string title;

    [ObservableProperty]
    private string description;

    public ObservableCollection<LearnerConcept> Concepts { get; } = new();

    public ICommand AddConceptCommand { get; }

    public ConceptViewModel()
    {
        AddConceptCommand = new Command(AddConcept);
    }

    public void AddConcept()
    {
        if (string.IsNullOrWhiteSpace(Title) || string.IsNullOrWhiteSpace(Description))
            return;

        Concepts.Add(new LearnerConcept
        {
            Title = Title,
            Description = Description
        });

        Title = string.Empty;
        Description = string.Empty;
    }
}
