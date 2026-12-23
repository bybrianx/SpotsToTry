using SpotsToTry.Models;

namespace SpotsToTry.Layout
{
    public partial class NavMenu
    {

        private bool _addACategoryOpen;
        private string? _draftCategory = string.Empty;
        private string? _categoryError;

        //private bool _addALocationOpen;
        //private string? _draftLocation = string.Empty;
        //private string? _locationError;

        //public void AddALocationDialog()
        //{
        //    _draftLocation = string.Empty;
        //    _locationError = null;
        //    _addALocationOpen = true;
        //}

        //private async Task SaveALocation()
        //{
        //    try
        //    {
        //        if (!await LocationStore.TryAddLocationAsync(_draftLocation))
        //        {
        //            _locationError = "Sign in and enter a unique location name.";
        //            return;
        //        }
        //        CloseAddLocationDialog();
        //    }
        //    catch (HttpRequestException)
        //    {
        //        _locationError = "Could not save the location";
        //    }
        //}

        //private void CloseAddLocationDialog()
        //{
        //    _addALocationOpen = false;
        //}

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
