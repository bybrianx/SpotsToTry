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
        private void SaveCategory() 
        {
            if (!CategoryStore.TryAddCategory(_draftCategory)) 
            {
                _categoryError = "Enter a new category name that isn't already in the list";
                return;
            }
            CloseAddCategoryDialog();
        }

        private void CloseAddCategoryDialog() 
        {
            _addACategoryOpen = false;
        }


    }
}
