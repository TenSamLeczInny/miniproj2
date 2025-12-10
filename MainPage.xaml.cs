using System.Collections.ObjectModel;

namespace miniproj2;

public partial class MainPage : ContentPage
{
    public ObservableCollection<Person> People { get; set; }

    bool isNewItem = false;
    Person currentEditing = null;
    string pickedPhotoPath = null;

    public MainPage()
    {
        InitializeComponent();
        People = new ObservableCollection<Person>();
        BindingContext = this;

        People.Add(new Person { FirstName = "Jan", LastName = "Kowalski", Phone = "123456789", Photo = "dotnet_bot.png" });
        
    }

    private void OnAddClicked(object sender, EventArgs e)
    {
        isNewItem = true;
        currentEditing = null;
        pickedPhotoPath = null;

        EntryFirstName.Text = "";
        EntryLastName.Text = "";
        EntryPhone.Text = "";
        EditPhoto.Source = null;

        EditOverlay.IsVisible = true;
        PeopleList.SelectedItem = null;
    }

    private void OnEditMode(object sender, EventArgs e)
    {
        if (PeopleList.SelectedItem is Person selected)
        {
            currentEditing = selected;
            isNewItem = false;
            pickedPhotoPath = null;

            EntryFirstName.Text = selected.FirstName;
            EntryLastName.Text = selected.LastName;
            EntryPhone.Text = selected.Phone;
            EditPhoto.Source = selected.Photo;

            EditOverlay.IsVisible = true;
        }
        else
        {
            DisplayAlert("Edytuj", "Wybierz osobę z listy do edycji.", "OK");
        }
    }

    private void OnDeleteMode(object sender, EventArgs e)
    {
        if (PeopleList.SelectedItem is Person selected)
        {
            People.Remove(selected);
            PeopleList.SelectedItem = null;
        }
        else
        {
            DisplayAlert("Usuń", "Wybierz osobę z listy do usunięcia.", "OK");
        }
    }

    private void OnPersonSelected(object sender, SelectionChangedEventArgs e)
    {

    }

    private async void OnPickPhoto(object sender, EventArgs e)
    {
        try
        {
            var result = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "Wybierz zdjęcie",
                FileTypes = FilePickerFileType.Images
            });

            if (result != null)
            {
                pickedPhotoPath = result.FullPath;
                EditPhoto.Source = pickedPhotoPath;
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Błąd", ex.Message, "OK");
        }
    }

    private void OnSaveClicked(object sender, EventArgs e)
    {
        if (isNewItem)
        {
            People.Add(new Person
            {
                FirstName = EntryFirstName.Text ?? "",
                LastName = EntryLastName.Text ?? "",
                Phone = EntryPhone.Text ?? "",
                Photo = string.IsNullOrEmpty(pickedPhotoPath) ? "dotnet_bot.png" : pickedPhotoPath
            });
        }
        else if (currentEditing != null)
        {
            currentEditing.FirstName = EntryFirstName.Text ?? "";
            currentEditing.LastName = EntryLastName.Text ?? "";
            currentEditing.Phone = EntryPhone.Text ?? "";
            if (!string.IsNullOrEmpty(pickedPhotoPath))
                currentEditing.Photo = pickedPhotoPath;
        }

        EditOverlay.IsVisible = false;
        currentEditing = null;
        isNewItem = false;
        pickedPhotoPath = null;
        PeopleList.SelectedItem = null;
    }

    private void OnCancelClicked(object sender, EventArgs e)
    {
        EditOverlay.IsVisible = false;
        currentEditing = null;
        isNewItem = false;
        pickedPhotoPath = null;
    }
}

public class Person
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Phone { get; set; }
    public string Photo { get; set; }
}