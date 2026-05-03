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
using System.Linq;

namespace TaskPro;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }
    CancellationTokenSource cts;
    
    private async void Button_Click(object sender, RoutedEventArgs e)
{
        cts = new CancellationTokenSource();
        var token = cts.Token;

        var text = textFromBox.Text;
        
        var useSentences = SentencesCheckBox.IsChecked == true;
        var useSymbols = SymbolsCheckBox.IsChecked == true;
        var useWords = WordsCheckBox.IsChecked == true;
        var useQuestions = AskingCheckBox.IsChecked == true;
        var useExclamations = ExclamationCheckBox.IsChecked == true;

        try
        {
            var result = await Task.Run(() =>
            {
                token.ThrowIfCancellationRequested();

                var sentences = useSentences
                    ? text.Count(c => c is '.' or '?' or '!')
                    : -1;

                var symbols = useSymbols
                    ? text.Length
                    : -1;

                var words = useWords
                    ? text.Split([' ', '\n', '\t'], StringSplitOptions.RemoveEmptyEntries).Length
                    : -1;

                var questions = useQuestions
                    ? text.Count(c => c == '?')
                    : -1;

                var exclamations = useExclamations
                    ? text.Count(c => c == '!')
                    : -1;

                return
                    $"Sentences: {(sentences == -1 ? "Not selected" : sentences.ToString())}\n" +
                    $"Symbols: {(symbols == -1 ? "Not selected" : symbols.ToString())}\n" +
                    $"Words: {(words == -1 ? "Not selected" : words.ToString())}\n" +
                    $"Questions: {(questions == -1 ? "Not selected" : questions.ToString())}\n" +
                    $"Exclamations: {(exclamations == -1 ? "Not selected" : exclamations.ToString())}";
            }, token);

            var choice = MessageBox.Show(
                "Where to show result?\nYes - File\nNo - on screen",
                "Choice",
                MessageBoxButton.YesNo);

            if (choice == MessageBoxResult.Yes)
            {
                await File.WriteAllTextAsync("statistics.txt", result, token);
            }
            else
            {
                textBlock.Text = result;
            }
        }
        catch (OperationCanceledException)
        {
            textBlock.Text = "";
        }
}   
    private void StopButton_Click(object sender, RoutedEventArgs e)
    {
        cts?.Cancel();
        //взагалі в цьому кейсі від цієї функції немає толку бо це занадто
        //легкі калькуляції і статистика рахується занадто швидко що користувач встигнув нажати стоп
    }
    
    
}