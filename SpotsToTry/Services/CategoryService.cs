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



    }
}
