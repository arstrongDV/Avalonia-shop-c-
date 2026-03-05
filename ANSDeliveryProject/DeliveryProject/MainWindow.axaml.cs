using Avalonia.Controls;
using Avalonia.Interactivity;
using System.Collections.ObjectModel;
using DeliveryProject.Models;

namespace DeliveryProject;

public partial class MainWindow : Window
{
    public ObservableCollection<DeliveryItem> Items { get; } = new();

    public MainWindow()
    {
        InitializeComponent();
        DataContext = this; // bind XAML
    }

    private void AddToListClick(object? sender, RoutedEventArgs e)
    {
        if (Box.SelectedItem is ComboBoxItem selectedItem)
        {
            string name = selectedItem.Content?.ToString() ?? "Unknown";

            // Assign weight based on item name
            int weight = name switch
            {
                "Fridge" => 100,
                "Laptop" => 20,
                "Sofa" => 50,
                "Elephant" => 5000,
                "Apples (1kg)" => 1,
                "Lighter" => 0,
                _ => 10
            };

            int price = name switch
            {
                "Fridge" => 400,
                "Laptop" => 200,
                "Sofa" => 150,
                "Elephant" => 15000,
                "Apples (1kg)" => 10,
                "Lighter" => 2,
                _ => 10
            };

            //decimal price = weight * 2;

            var item = new DeliveryItem(name, weight, price);
            Items.Add(item);

            UpdateSummary();
        }
    }

    private void UpdateSummary()
    {
        int totalWeight = 0;
        decimal totalPrice = 0;

        decimal deliveryPrice = 0;

        foreach (var item in Items)
        {
            totalWeight += item.WeightKg;
            totalPrice += item.Price;
        }

        if(totalWeight <= 300 && totalPrice < 500){
            deliveryPrice = 24;
        }
        if(totalWeight <= 300 && totalPrice >= 500){
            deliveryPrice = 0;
        }
        if(totalWeight >= 300){
            deliveryPrice = (totalWeight - 300) * 2;
        }

        TotalCountText.Text = $"Items: {Items.Count}";
        TotalWeightText.Text = $"Weight: {totalWeight} kg";
        PriceText.Text = $"Price: {totalPrice} zł";
        TotalDeliveryPriceText.Text = $"Delivery: {deliveryPrice}zł";
        TotalPriceText.Text = $"Total price including delivery: {totalPrice} + {deliveryPrice} = {totalPrice+deliveryPrice} zł";
    }

    private void DeleteItemClick(object? sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.DataContext is DeliveryItem item)
        {
            Items.Remove(item);
            UpdateSummary();
        }
    }
}
