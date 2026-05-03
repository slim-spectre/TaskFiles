using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Path = System.IO.Path;

namespace TaskPro2;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private async void Button_Click(object sender, RoutedEventArgs e)
    {
        var result = await Task.Run(() =>
        {
            var source = textForSource.Text;
            var dest = textForDestination.Text;
            var added = 0;
            var duplicates = 0;
            var files = Directory.GetFiles(source);
            foreach (var file in files)
            {
                var fileName = Path.GetFileName(file);
                var destPath = Path.Combine(dest, fileName);
                if (!File.Exists(destPath))
                {
                    File.Move(file, destPath);
                    added++;
                }else duplicates++;
            }


            return (added, duplicates);
        });

        var AmountOfFilesAdded = result.added;
        var AmountOfDupli = result.duplicates;
        
        ;
        var choice = MessageBox.Show("Do you want to see the zvit?","Choice",
                MessageBoxButton.YesNo);

        if (choice == MessageBoxResult.Yes)
        {
            textBlock.Text = $"Throughout our calculation we moved {AmountOfFilesAdded} in  Destination FOLDER!!!" +
                             $"AND WE FOUND {AmountOfDupli} DUPLICATED FILES!!!!!!";
        }
        else
        {
            textBlock.Text = "Nothing to see here";
        }
            
    
    }
}