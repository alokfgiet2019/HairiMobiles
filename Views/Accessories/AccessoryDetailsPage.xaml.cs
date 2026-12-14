
using System.Collections.ObjectModel;
using System.Linq;
using HairiMobilesApp.Models;
using HairiMobilesApp.Services;

namespace HairiMobilesApp.Views.Accessories;

public partial class AccessoryDetailsPage : ContentPage, IQueryAttributable
{
    private Accessory? _accessory;

    public Accessory? Accessory
    {
        get => _accessory;
        set
        {
            _accessory = value;
            OnPropertyChanged();
        }
    }

    public ObservableCollection<Accessory> RelatedAccessories { get; } = new();

    public ObservableCollection<AccessorySpecificationGroup> SpecificationGroups { get; } = new();

    private readonly AccessoryService _accessoryService = new();
    private readonly CartService _cartService = new();

    public AccessoryDetailsPage()
    {
        InitializeComponent();
        BindingContext = this;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (!query.TryGetValue("Accessory", out var value) ||
            value is not Accessory selectedAccessory)
            return;

        // Load accessory images
        if (selectedAccessory.Images == null ||
            selectedAccessory.Images.Count == 0)
        {
            selectedAccessory.Images = new List<string>();

            if (!string.IsNullOrWhiteSpace(selectedAccessory.Image))
            {
                selectedAccessory.Images.Add(selectedAccessory.Image);
            }
        }

        Accessory = selectedAccessory;

        SpecificationGroups.Clear();

        foreach (var group in selectedAccessory.Specifications.GroupBy(s => s.Category))
        {
            SpecificationGroups.Add(new AccessorySpecificationGroup
            {
                Key = group.Key,
                Value = group.ToList()
            });
        }

        RelatedAccessories.Clear();

        foreach (var item in _accessoryService.GetAccessories()
                     .Where(a => a.Id != selectedAccessory.Id))
        {
            RelatedAccessories.Add(item);
        }

        // Collapse all sections when a new accessory opens

        SetExpanded(SpecificationsContent, SpecificationsArrow, false);
        SetExpanded(DescriptionContent, DescriptionArrow, false);
        SetExpanded(WarrantyContent, WarrantyArrow, false);
        SetExpanded(ManufacturerContent, ManufacturerArrow, false);
        SetExpanded(BoxContent, BoxArrow, false);

        PinCodeEntry.Text = "";
        DeliveryMessage.Text = "Enter PIN code to check delivery.";
    }

    private static void SetExpanded(
        VisualElement content,
        Label arrow,
        bool expanded)
    {
        content.IsVisible = expanded;
        arrow.Text = expanded ? "⌃" : "⌄";
    }

    private void OnSpecificationsTapped(object sender, TappedEventArgs e)
    {
        SetExpanded(
            SpecificationsContent,
            SpecificationsArrow,
            !SpecificationsContent.IsVisible);
    }

    private void OnDescriptionTapped(object sender, TappedEventArgs e)
    {
        SetExpanded(
            DescriptionContent,
            DescriptionArrow,
            !DescriptionContent.IsVisible);
    }

    private void OnWarrantyTapped(object sender, TappedEventArgs e)
    {
        SetExpanded(
            WarrantyContent,
            WarrantyArrow,
            !WarrantyContent.IsVisible);
    }

    private void OnManufacturerTapped(object sender, TappedEventArgs e)
    {
        SetExpanded(
            ManufacturerContent,
            ManufacturerArrow,
            !ManufacturerContent.IsVisible);
    }

    private void OnBoxTapped(object sender, TappedEventArgs e)
    {
        SetExpanded(
            BoxContent,
            BoxArrow,
            !BoxContent.IsVisible);
    }

    private async void OnCheckDeliveryClicked(object sender, EventArgs e)
    {
        string pin = PinCodeEntry.Text?.Trim() ?? "";

        if (pin.Length != 6 || !pin.All(char.IsDigit))
        {
            await DisplayAlert(
                "Invalid PIN",
                "Enter a valid 6-digit PIN code.",
                "OK");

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
        if (Accessory == null)
            return;

        string accessoryImage = Accessory.Images?.FirstOrDefault()
                               ?? Accessory.Image
                               ?? "";

        _cartService.AddToCart(
            Accessory.Id + 1000,
            Accessory.Name,
            Accessory.Price,
            accessoryImage);

        await DisplayAlert(
            "Hairi Mobiles",
            "Accessory added to cart successfully!",
            "OK");
    }


    private async void OnBuyNowClicked(object sender, EventArgs e)
    {
        if (Accessory == null)
            return;

        string accessoryImage = Accessory.Images?.FirstOrDefault()
                                ?? Accessory.Image
                                ?? "";

        _cartService.SetBuyNowItem(
            Accessory.Id + 1000,
            Accessory.Name,
            Accessory.Price,
            accessoryImage);

        await Shell.Current.GoToAsync("checkout");
    }


    private async void OnRelatedAccessoryTapped(object sender, TappedEventArgs e)
    {
        if (sender is Border border &&
            border.BindingContext is Accessory selectedAccessory)
        {
            await Shell.Current.GoToAsync(
                "accessorydetails",
                new Dictionary<string, object>
                {
                    ["Accessory"] = selectedAccessory
                });
        }
    }
}

public class AccessorySpecificationGroup
{
    public string Key { get; set; } = string.Empty;

    public List<ProductSpecification> Value { get; set; } = new();
}
