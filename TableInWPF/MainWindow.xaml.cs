using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace TableInWPF;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{

    private ObservableCollection<Pet> pets = new ObservableCollection<Pet>
    {
        new Pet { Name = "Барсик", Description = "Красивый кот", Age = 3 },
        new Pet { Name = "Мурзик", Description = "Ленивый кот",  Age = 5 },
        new Pet { Name = "Шарик",  Description = "Весёлый пёс",  Age = 2 },
    };

    private Pet? updatingPet;

    public MainWindow()
    {
        InitializeComponent();

       
        DataGridPets.ItemsSource = pets;
    }

   
    private bool ValidateInputs(TextBox tbName, TextBox tbDescription, TextBox tbAge)
    {
        bool isValid = true;

       
        if (string.IsNullOrWhiteSpace(tbName.Text))
        {
            tbName.Foreground = Brushes.Red;
            isValid = false;
        }
        else tbName.ClearValue(Control.ForegroundProperty);

        if (string.IsNullOrWhiteSpace(tbDescription.Text))
        {
            tbDescription.Foreground = Brushes.Red;
            isValid = false;
        }
        else tbDescription.ClearValue(Control.ForegroundProperty);


        if (!int.TryParse(tbAge.Text, out var age) || age <= 0)
        {
            tbAge.Foreground = Brushes.Red;
            isValid = false;
        }
        else tbAge.ClearValue(Control.ForegroundProperty);

        return isValid;
    }


    private void ButtonAddPet_Click(object sender, RoutedEventArgs e)
    {
        if (!ValidateInputs(TextBoxNameAdd, TextBoxDescriptionAdd, TextBoxAgeAdd))
            return;

        var pet = new Pet
        {
            Name = TextBoxNameAdd.Text,
            Description = TextBoxDescriptionAdd.Text,
            Age = int.Parse(TextBoxAgeAdd.Text),
        };

        pets.Add(pet);

        TextBoxNameAdd.Text = string.Empty;
        TextBoxDescriptionAdd.Text = string.Empty;
        TextBoxAgeAdd.Text = string.Empty;
    }


    private void DataGridPets_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (DataGridPets.SelectedItem is Pet pet)
        {
          
            updatingPet = pet;
            UpdatingForm.Visibility = Visibility.Visible;

           
            TextBoxNameUpdate.Text = pet.Name;
            TextBoxDescriptionUpdate.Text = pet.Description;
            TextBoxAgeUpdate.Text = pet.Age.ToString();
        }
        else
        {
            UpdatingForm.Visibility = Visibility.Hidden;
            updatingPet = null;
        }
    }

    private void ButtonUpdatePet_Click(object sender, RoutedEventArgs e)
    {
        if (updatingPet == null) return;

        if (!ValidateInputs(TextBoxNameUpdate, TextBoxDescriptionUpdate, TextBoxAgeUpdate))
            return;

        
        updatingPet.Name = TextBoxNameUpdate.Text;
        updatingPet.Description = TextBoxDescriptionUpdate.Text;
        updatingPet.Age = int.Parse(TextBoxAgeUpdate.Text);


        var newList = pets.ToList();          

   
        DataGridPets.ItemsSource = null;
        DataGridPets.ItemsSource = newList;


        UpdatingForm.Visibility = Visibility.Hidden;
        updatingPet = null;
        DataGridPets.SelectedItem = null;
    }


    private void ButtonDeleteSelectedPet_Click(object sender, RoutedEventArgs e)
    {
        if (updatingPet == null) return;


        pets.Remove(updatingPet);

       
        UpdatingForm.Visibility = Visibility.Hidden;
        updatingPet = null;
        DataGridPets.SelectedItem = null;
    }
}