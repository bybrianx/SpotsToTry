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


        //private bool _addASpotIsOpen;
        //private Spot _draftSpot = new();
        //public void AddASpotDialog()
        //{
        //    _draftSpot = new Spot();
        //    _addASpotIsOpen = true;
        //}
        //private void CloseAddASpotDialog()
        //{
        //    _addASpotIsOpen = false;
        //}

        //public void AddASpot(Spot newSpot)
        //{
        //    Spot spot = new Spot
        //    {
        //        Id = ExampleSpots.Select(spot => spot.Id).DefaultIfEmpty().Max() + 1,
        //        Name = newSpot.Name,
        //        Location = newSpot.Location,
        //        Category = newSpot.Category,
        //        Address = newSpot.Address,
        //        Notes = newSpot.Notes,
        //        Rating = newSpot.Rating,
        //        haveVisited = false
        //    };

        //    ExampleSpots.Add(spot);
        //    FilterLocations();
        //    CloseAddASpotDialog();
        //}


    }
}
