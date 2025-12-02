

namespace zadanie3
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private string GetValidatedText(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return null;
            }

            if (!input.EndsWith(".txt"))
            {
                return null;
            }

            return input;
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            string noteText = NoteEditor.Text;
            string fileName = Path.Combine(FileSystem.AppDataDirectory, "moja_notatka.txt");

            try
            {
                await File.WriteAllTextAsync(fileName, noteText);
                await DisplayAlert("Sukces", "Notatka została zapisana.", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Błąd", $"Wystąpił błąd podczas zapisywania notatki: {ex.Message}", "OK");
            }

        }

        private async void OnLoadClicked(object sender, EventArgs e)
        {
            string fileName = Path.Combine(FileSystem.AppDataDirectory, "moja_notatka.txt");
            try
            {
                if (File.Exists(fileName))
                {
                    string noteText = await File.ReadAllTextAsync(fileName);
                    NoteEditor.Text = noteText;
                    await DisplayAlert("Sukces", "Notatka została załadowana.", "OK");
                }
                else
                {
                    await DisplayAlert("Błąd", "Plik notatki nie istnieje.", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Błąd", $"Wystąpił błąd podczas ładowania notatki: {ex.Message}", "OK");
            }
        }

        private async void OnDeleteClicked(object sender, EventArgs e)
        {
            string fileName = Path.Combine(FileSystem.AppDataDirectory, "moja_notatka.txt");
            try
            {
                if (File.Exists(fileName))
                {
                    File.Delete(fileName);
                    NoteEditor.Text = string.Empty;
                    await DisplayAlert("Sukces", "Notatka została usunięta.", "OK");
                }
                else
                {
                    await DisplayAlert("Błąd", "Plik notatki nie istnieje.", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Błąd", $"Wystąpił błąd podczas usuwania notatki: {ex.Message}", "OK");
            }
        }
    }
}
