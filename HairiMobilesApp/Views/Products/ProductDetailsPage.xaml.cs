
using System.Collections.ObjectModel;
using System.Linq;
using HairiMobilesApp.Models;
using HairiMobilesApp.Services;

namespace HairiMobilesApp.Views.Products;

public partial class ProductDetailsPage : ContentPage, IQueryAttributable
{
    private Product? _product;

    public Product? Product
    {
        get => _product;
        set
        {
            _product = value;
            OnPropertyChanged();
        }
    }

    public ObservableCollection<Product> RelatedProducts { get; } = new();

    public ObservableCollection<ProductSpecificationGroup> SpecificationGroups { get; } = new();

    private readonly ProductService _productService = new();
    private readonly CartService _cartService = new();

    public ProductDetailsPage()
    {
        InitializeComponent();
        BindingContext = this;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (!query.TryGetValue("Product", out var value) ||
            value is not Product selectedProduct)
            return;

        // Use the main image if the image gallery is empty
        if (selectedProduct.Images == null ||
            selectedProduct.Images.Count == 0)
        {
            selectedProduct.Images = new List<string>();

            if (!string.IsNullOrWhiteSpace(selectedProduct.Image))
            {
                selectedProduct.Images.Add(selectedProduct.Image);
            }
        }

        Product = selectedProduct;

        SpecificationGroups.Clear();

        foreach (var group in selectedProduct.Specifications.GroupBy(s => s.Category))
        {
            SpecificationGroups.Add(new ProductSpecificationGroup
            {
                Key = group.Key,
                Value = group.ToList()
            });
        }

        RelatedProducts.Clear();

        foreach (var item in _productService.GetProducts()
                     .Where(p => p.Id != selectedProduct.Id))
        {
            RelatedProducts.Add(item);
        }

        // Collapse all sections when a new product opens
        SetExpanded(SpecificationsContent, SpecificationsArrow, false);
        SetExpanded(DescriptionContent, DescriptionArrow, false);
        SetExpanded(WarrantyContent, WarrantyArrow, false);
        SetExpanded(ManufacturerContent, ManufacturerArrow, false);
        SetExpanded(BoxContent, BoxArrow, false);

        PinCodeEntry.Text = "";
        DeliveryMessage.Text = "Enter PIN code to check delivery.";
    }

    private static void SetExpanded(VisualElement content, Label arrow, bool expanded)
    {
        content.IsVisible = expanded;
        arrow.Text = expanded ? "⌃" : "⌄";
    }

    private void OnSpecificationsTapped(object sender, TappedEventArgs e)
    {
        SetExpanded(SpecificationsContent, SpecificationsArrow,
            !SpecificationsContent.IsVisible);
    }

    private void OnDescriptionTapped(object sender, TappedEventArgs e)
    {
        SetExpanded(DescriptionContent, DescriptionArrow,
            !DescriptionContent.IsVisible);
    }

    private void OnWarrantyTapped(object sender, TappedEventArgs e)
    {
        SetExpanded(WarrantyContent, WarrantyArrow,
            !WarrantyContent.IsVisible);
    }

    private void OnManufacturerTapped(object sender, TappedEventArgs e)
    {
        SetExpanded(ManufacturerContent, ManufacturerArrow,
            !ManufacturerContent.IsVisible);
    }

    private void OnBoxTapped(object sender, TappedEventArgs e)
    {
        SetExpanded(BoxContent, BoxArrow, !BoxContent.IsVisible);
    }

    private async void OnCheckDeliveryClicked(object sender, EventArgs e)
    {
        string pin = PinCodeEntry.Text?.Trim() ?? "";

        if (pin.Length != 6 || !pin.All(char.IsDigit))
        {
            await DisplayAlert("Invalid PIN", "Enter a valid 6-digit PIN code.", "OK");
            return;
        }

        DeliveryMessage.Text =
            $"PIN {pin} entered. Delivery availability will be confirmed by the shop.";

        await DisplayAlert(
            "Delivery Check",
            "PIN code format is valid. Live delivery service is not connected yet.",
            "OK");
    }


    private async void OnAddToCartClicked(object sender, EventArgs e)
    {
        if (Product == null)
            return;

        string productImage = Product.Images?.FirstOrDefault()
                              ?? Product.Image
                              ?? "";

        _cartService.AddToCart(
            Product.Id,
            Product.Name,
            Product.Price,
            productImage);

        await DisplayAlert("Image Test", $"Image: {productImage}", "OK");

        await DisplayAlert(
            "Hairi Mobiles",
            "Product added to cart successfully!",
            "OK");
    }



    private async void OnBuyNowClicked(object sender, EventArgs e)
    {
        if (Product == null)
            return;

        string productImage = Product.Images?.FirstOrDefault()
                              ?? Product.Image
                              ?? "";

        _cartService.SetBuyNowItem(
            Product.Id,
            Product.Name,
            Product.Price,
            productImage);


        await Shell.Current.GoToAsync("checkout");
    }


    private async void OnRelatedProductTapped(object sender, TappedEventArgs e)
    {
        if (sender is Border border &&
            border.BindingContext is Product selectedProduct)
        {
            await Shell.Current.GoToAsync(
                "productdetails",
                new Dictionary<string, object>
                {
                    ["Product"] = selectedProduct
                });
        }
    }
}

public class ProductSpecificationGroup
{
    public string Key { get; set; } = string.Empty;

    public List<ProductSpecification> Value { get; set; } = new();
}
