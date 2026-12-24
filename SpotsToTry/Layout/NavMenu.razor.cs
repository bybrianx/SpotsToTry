using SpotsToTry.Models;

namespace SpotsToTry.Layout
{
    public partial class NavMenu
    {

        private bool _addACategoryOpen;
        private string? _draftCategory = string.Empty;
        private string? _categoryError;

        public void AddACategoryDialog() 
        {
            _draftCategory = string.Empty;
            _categoryError = null;
            _addACategoryOpen = true;
        }
        private async Task SaveCategory()
        {
            try
            {
                if (!await CategoryStore.TryAddCategoryAsync(_draftCategory))
                {
                    _categoryError = "Sign in and enter a unique category name.";
                    return;
                }

                CloseAddCategoryDialog();
            }
            catch (HttpRequestException)
            {
                _categoryError = "Could not save the category.";
            }
        }

        private void CloseAddCategoryDialog() 
        {
            _addACategoryOpen = false;
        }

        protected override void OnInitialized()
        {
            CategoryStore.Changed += RefreshCategories;
        }

        private void RefreshCategories()
        {
            _ = InvokeAsync(StateHasChanged);
        }

        public void Dispose()
        {
            CategoryStore.Changed -= RefreshCategories;
        }


    }
}
