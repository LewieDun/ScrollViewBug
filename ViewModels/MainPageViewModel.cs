using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace ScrollViewBug.ViewModels;

public partial class MainPageViewModel : ObservableObject
{
    private static readonly string[] SampleFoods =
    {
        "Chicken Breast",
        "Broccoli",
        "Sweet Potato",
        "Salmon",
        "Brown Rice",
        "Eggs",
        "Greek Yogurt",
        "Almonds",
        "Oatmeal",
        "Banana"
    };

    public ObservableCollection<MealSection> MealSections { get; }

    [ObservableProperty]
    private string currentDay = "No day loaded";

    public MainPageViewModel()
    {
        MealSections = new ObservableCollection<MealSection>
        {
            new MealSection { Name = "Breakfast" },
            new MealSection { Name = "Lunch" },
            new MealSection { Name = "Dinner" },
            new MealSection { Name = "Snack" }
        };
    }

    [RelayCommand]
    private void LoadDay1()
    {
        CurrentDay = "Day 1 (5 items per section)";
        var random = new Random();

        foreach (var section in MealSections)
        {
            var foods = new List<FoodEntry>();
            for (int i = 0; i < 5; i++)
            {
                foods.Add(RandomFood(random));
            }
            section.UpdateFrom(foods);
        }
    }

    [RelayCommand]
    private void LoadDay2()
    {
        CurrentDay = "Day 2 (0-1 items per section)";
        var random = new Random();

        foreach (var section in MealSections)
        {
            var foods = new List<FoodEntry>();
            int foodCount = random.Next(0, 2); // 0 or 1
            for (int i = 0; i < foodCount; i++)
            {
                foods.Add(RandomFood(random));
            }
            section.UpdateFrom(foods);
        }
    }

    private FoodEntry RandomFood(Random random)
    {
        var foodName = SampleFoods[random.Next(SampleFoods.Length)];
        var calories = random.Next(50, 500);
        return new FoodEntry(foodName, calories);
    }
}

public partial class MealSection : ObservableObject
{
    public string Name { get; set; } = string.Empty;

    [ObservableProperty]
    private decimal totalCalories;

    public ObservableCollection<FoodEntry> Foods { get; } = new();

    public void UpdateFrom(List<FoodEntry> entries)
    {
        Foods.Clear();
        foreach (var entry in entries)
        {
            Foods.Add(entry);
        }
        RecalcTotals();
    }

    private void RecalcTotals()
    {
        TotalCalories = Foods.Sum(f => f.Calories);
    }
}

public record FoodEntry(string Name, decimal Calories);
