using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using MudBlazor;
using SpotsToTry.Models;

namespace SpotsToTry.Pages
{
    public partial class Home
    {

        [SupplyParameterFromQuery(Name = "status")]
        public string? SelectedStatus { get; set; }

        private string PlacesTitle
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(SelectedCategory))
                    return SelectedCategory;

                return SelectedStatus switch
                {
                    "to-visit" => "To Visit",
                    "visited" => "Visited",
                    _ => "All Places"
                };
            }
        }

        // --------- sign in stuff
        private List<Spot> ListOfSpots = [];
        private const string TokenKey = "spots-to-try-access-token";
        private string? _accessToken;
        private string _email = "";
        private string _password = "";
        private bool _signingIn;
        private bool _saving;

        protected override async Task OnInitializedAsync()
        {
            LocationStore.Changed += RefreshLocations;
            _accessToken = await JS.InvokeAsync<string?>("sessionStorage.getItem", TokenKey);
            if (_accessToken is not null)
                await LoadSpotsAsync(_accessToken);
        }

        private async Task SignInAsync()
        {
            if (_signingIn)
                return;

            _signingIn = true;
            try
            {
                var token = await SpotStore.SignInAsync(_email.Trim(), _password);
                await JS.InvokeVoidAsync("sessionStorage.setItem", TokenKey, token);
                _accessToken = token;
                _password = "";
                await LoadSpotsAsync(token);
            }
            catch (HttpRequestException ex)
            {
                Snackbar.Add($"Sign-in failed: {ex.Message}", Severity.Error);
            }
            finally
            {
                _signingIn = false;
            }
        }


        private async Task LoadSpotsAsync(string token)
        {
            try
            {
                var spots = await SpotStore.GetSpotsAsync(token);

                if (_accessToken != token)
                    return;
                await CategoryStore.LoadCategoriesAsync(token);

                if (_accessToken != token)
                    return;
                await LocationStore.LoadLocationsAsync(token);

                if (_accessToken != token)
                    return;

                if (_accessToken == token)
                {
                    ListOfSpots = spots;
                    FilterLocations();
                }
            }
            catch (HttpRequestException ex)
            {
                if (_accessToken != token)
                    return;

                if (ex.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    await SignOutAsync();
                    Snackbar.Add("Your session expired. Sign in again.", Severity.Warning);
                    return;
                }

                Snackbar.Add($"Could not load spots: {ex.Message}", Severity.Error);
            }
        }

        private async Task SignOutAsync()
        {
            _accessToken = null;
            ListOfSpots.Clear();
            CategoryStore.ResetCategories();
            LocationStore.ResetLocations();
            _selectedLocation = "All Locations";
            FilterLocations();
            CloseAddASpotDialog();
            CloseSpotDetails();
            CancelEditingSpot();
            await JS.InvokeVoidAsync("sessionStorage.removeItem", TokenKey);
        }

        [SupplyParameterFromQuery(Name ="category")]
        public string? SelectedCategory { get; set; }

        // starts off with all locations to begin with
        private string _selectedLocation = "All Locations";

        // uses this to get the spots in that specific location
        private List<Spot> VisibleSpots { get; set; } = [];

        public void FilterLocations() 
        {
            // new list
            List<Spot> filteredlist = new List<Spot>();

            foreach(Spot spot in ListOfSpots) 
            {
                if (SelectedStatus == "to-visit" && spot.haveVisited == true)
                    continue;

                if (SelectedStatus == "visited" && spot.haveVisited != true)
                    continue;

                //check if location matches
                bool isLocationGood = false;
                if (_selectedLocation =="All Locations") 
                {
                    isLocationGood = true;
                }
                else if (string.Equals(spot.Location, _selectedLocation, StringComparison.OrdinalIgnoreCase))
                {
                    isLocationGood = true;
                }

                // check if category matches
                bool isCategoryGood = false;
                if (SelectedCategory == "" || SelectedCategory == null) 
                {
                    isCategoryGood = true;
                }
                else if (spot.Category.ToLower() == SelectedCategory.ToLower()) 
                {
                    isCategoryGood = true;
                }

                //if both are true add to list
                if (isLocationGood == true && isCategoryGood == true) 
                {
                    filteredlist.Add(spot);
                }
            }
            //replace
            VisibleSpots = filteredlist;
        }

        // ------------------------------------ Open up spot details
        private Spot? _selectedSpot;
        private bool _spotDetailsOpen;
        private readonly DialogOptions _topCenter = new() { Position = DialogPosition.Center, MaxWidth= MaxWidth.Large, FullWidth=true};
        public void OpenSpotDetails(Spot spot) 
        {
            CancelEditingSpot();

            _selectedSpot = spot;
            _spotDetailsOpen = true;
        }
        private void CloseSpotDetails()
        {
            CancelEditingSpot();

            _spotDetailsOpen = false;
        }


        //----------------------------------- adding a new spot
        private bool _addASpotIsOpen;
        private Spot _draftSpot = new();
        public void AddASpotDialog() 
        {
            _draftSpot = new Spot { haveVisited = false};
            _addASpotIsOpen = true;
        }
        private void CloseAddASpotDialog() 
        {
            _addASpotIsOpen = false;
        }

        public async Task AddASpot(Spot newSpot)
        {
            if (_accessToken is not { } token || _saving)
                return;

            if (string.IsNullOrWhiteSpace(newSpot.Name) || string.IsNullOrWhiteSpace(newSpot.Category) || string.IsNullOrWhiteSpace(newSpot.Location))
            {
                Snackbar.Add("Enter a name and choose a category and location.", Severity.Warning);
                return;
            }

            _saving = true;
            try
            {
                var saved = await SpotStore.AddSpotAsync(newSpot, token);
                if (_accessToken == token)
                {
                    ListOfSpots.Insert(0, saved);
                    FilterLocations();
                    CloseAddASpotDialog();
                }
            }
            catch (HttpRequestException ex)
            {
                Snackbar.Add($"Could not add spot: {ex.Message}", Severity.Error);
            }
            finally
            {
                _saving = false;
            }
        }


        //----------------------------------- edit a place
        private Spot? _editDraft;
        private string? _editError;

        private void StartEditingSpot() 
        {
            if (_selectedSpot == null) 
            {
                return;
            }

            _editDraft = new Spot
            {
                Name = _selectedSpot.Name,
                Category = _selectedSpot.Category,
                Location = _selectedSpot.Location,
                Address = _selectedSpot.Address,
                Rating = _selectedSpot.Rating,
                Notes = _selectedSpot.Notes,
                haveVisited = _selectedSpot.haveVisited ?? false

            };
            _editError = null;
        }

        private void CancelEditingSpot() 
        {
            _editDraft = null;
            _editError = null;
        }

        private async Task SaveSpotEdits() 
        {
            if (_selectedSpot == null || _editDraft is null) 
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(_editDraft.Name) || string.IsNullOrWhiteSpace(_editDraft.Category) || string.IsNullOrWhiteSpace(_editDraft.Location))
            {
                _editError = "Enter a name and choose a category and location";
                return;
            }

            if (_accessToken is not { } token || _saving)
                return;

            _saving = true;
            try
            {
                var saved = await SpotStore.UpdateSpotAsync(_selectedSpot.Id, _editDraft, token);
                if (_accessToken == token)
                {
                    var index = ListOfSpots.FindIndex(spot => spot.Id == saved.Id);
                    if (index >= 0)
                        ListOfSpots[index] = saved;

                    _selectedSpot = saved;
                    FilterLocations();
                    CancelEditingSpot();
                }
            }
            catch (HttpRequestException ex)
            {
                _editError = $"Could not save changes: {ex.Message}";
            }
            finally
            {
                _saving = false;
            }

        }

        //----------------- deleting a spot
        private async Task DeleteSelectedSpotAsync()
        {
            var spot = _selectedSpot;
            var token = _accessToken;

            if (spot == null || token == null || _saving)
            {
                return;
            }

            _saving = true;
            _editError = null;

            try
            {
                bool confirmed = await JS.InvokeAsync<bool>(
                    "confirm", $"Delete \"{spot.Name}\"? This cannot be undone.");

                if (!confirmed)
                {
                    return;
                }

                await SpotStore.DeleteSpotAsync(spot.Id, token);

                if (_accessToken == token)
                {
                    ListOfSpots.RemoveAll(item => item.Id == spot.Id);
                    FilterLocations();
                    CancelEditingSpot();
                    CloseSpotDetails();
                    _selectedSpot = null;
                }
            }
            catch (HttpRequestException ex)
            {
                _editError = $"Could not delete spot: {ex.Message}";
            }
            finally
            {
                _saving = false;
            }
        }

        //----------------------------- this is for adding a location
        private bool _addALocationOpen;
        private string? _draftLocation = string.Empty;
        private string? _locationError;

        public void AddALocationDialog()
        {
            _draftLocation = string.Empty;
            _locationError = null;
            _addALocationOpen = true;
        }

        private async Task SaveALocation()
        {
            try
            {
                if (!await LocationStore.TryAddLocationAsync(_draftLocation))
                {
                    _locationError = "Sign in and enter a unique location name.";
                    return;
                }
                CloseAddLocationDialog();
            }
            catch (HttpRequestException)
            {
                _locationError = "Could not save the location";
            }
        }

        private void CloseAddLocationDialog()
        {
            _addALocationOpen = false;
        }
        //=-------- end of adding location

        protected override void OnParametersSet()
        {
            FilterLocations();
        }

        private void RefreshLocations()
        {
            _ = InvokeAsync(StateHasChanged);
        }

        public void Dispose()
        {
            _accessToken = null;
            LocationStore.Changed -= RefreshLocations;
        }

    }
}
