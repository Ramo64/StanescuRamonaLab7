using StanescuRamonaLab7.Models;

namespace StanescuRamonaLab7;

public partial class ListPage : ContentPage
{
	public ListPage()
	{
		InitializeComponent();
	}
    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;
        slist.Date = DateTime.UtcNow;
        Shop selectedShop = (ShopPicker.SelectedItem as Shop);
        slist.ShopID = selectedShop.ID;
        await App.Database.SaveShopListAsync(slist);
        await Navigation.PopAsync();
    }
    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;
        await App.Database.DeleteShopListAsync(slist);
        await Navigation.PopAsync();
    }

    async void OnChooseButtonClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ProductPage((ShopList)
       this.BindingContext)
        {
            BindingContext = new Product()
        });

    }
    async void OnDeleteItemButtonClicked(object sender, EventArgs e)
    {
        var selected = listView.SelectedItem as Product;
        if (selected == null)
        {
            await DisplayAlert("Eroare", "Selectează un produs pentru a-l șterge.", "OK");
            return;
        }

        var shopl = (ShopList)BindingContext;

        bool confirm = await DisplayAlert("Confirmare",
            $"Ștergi produsul '{selected.Description}' din lista '{shopl.Description}'?",
            "Da", "Nu");

        if (!confirm) return;

        await App.Database.DeleteListProductAsync(shopl.ID, selected.ID);

        listView.ItemsSource = await App.Database.GetListProductsAsync(shopl.ID);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var items = await App.Database.GetShopsAsync();
        ShopPicker.ItemsSource = (System.Collections.IList)items;
        ShopPicker.ItemDisplayBinding = new Binding("ShopDetails");

        var shopl = (ShopList)BindingContext;

        listView.ItemsSource = await App.Database.GetListProductsAsync(shopl.ID);
    }
}