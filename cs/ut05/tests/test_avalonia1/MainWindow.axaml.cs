using Avalonia.Controls;
using Avalonia.Interactivity;

namespace test_avalonia1;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void Saludar_Click(object? sender, RoutedEventArgs e)
    {
        string nombre = txtNombre.Text ?? "";
        if (chkFormal.IsChecked ?? false)
        {
            txtResultado.Text = $"Buenos días, {nombre}";
        }
        else
        {
            txtResultado.Text = $"¡Qué pasa, {nombre}!";            
        }
    }
}