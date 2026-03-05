using Avalonia.Controls;
using Avalonia.Interactivity;
using System.IO;

namespace TransportCalculator;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void ButtonClear_OnClick(object? sender, RoutedEventArgs e)
    {
        Clear();
    }
    private void Clear()
    {
        InputFirstName.Clear();
        InputLasttName.Clear();

        StatusText.Text = "Cleared";
    }

    private void ButtonSave_OnClick(object? sender, RoutedEventArgs e)
    {
        var firstName = InputFirstName.Text;
        var lasttName = InputLasttName.Text;

        if(string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lasttName)){
            StatusText.Text = "You should input some data!";
            return;
        }

        using var file = new StreamWriter("output.dat", append: true);
        file.WriteLine($"{firstName} {lasttName}");
        Clear(); 
        StatusText.Text = "Saved";
    }
}
