using MudBlazor;

namespace SpotsToTry.Services
{
    public class CategoryService
    {

        private readonly List<string> _categories = ["Restaurants", "Bar", "Outdoor Activities", "Coffee Shops", "Nightlife"];

        public IReadOnlyList<string> Categories => _categories;

        public bool TryAddCategory(string? name) 
        {
            if (string.IsNullOrWhiteSpace(name)) 
            {
                return false;
            }

            if (_categories.Contains(name, StringComparer.OrdinalIgnoreCase)) 
            {
                return false;
            }

            _categories.Add(name);
            return true;
        }

        public string GetIcon(string? category) 
        {
            switch (category?.ToLowerInvariant()) 
            {
                case "restaurants":
                    return Icons.Material.Filled.RestaurantMenu;
                case "bar":
                    return Icons.Material.Filled.LocalBar;
                case "outdoor activities":
                    return Icons.Material.Filled.Hiking;
                case "coffee shops":
                    return Icons.Material.Filled.LocalCafe;
                case "nightlife":
                    return Icons.Material.Filled.Nightlife;
                default:
                    return Icons.Material.Filled.Place;
            }
        }



    }
}
