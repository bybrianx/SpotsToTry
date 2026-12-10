using System.Text.Json.Serialization;

namespace SpotsToTry.Models
{
    public class Spot
    {
        public uint Id 
        {
            get; set;
        }

        public string Name 
        {
            get; set;
        }

        public string Category
        {
            get; set;
        }
        //public List<string>? Category { get; set; } = ["hello", "Testing"];
        public string Location 
        { 
            get; set;
        }

        [JsonPropertyName("have_visited")]
        public bool? haveVisited 
        { 
            get; set;
        }

        public string? Address 
        { 
            get; set;
        }

        public int? Rating 
        { 
            get; set;
        }

        public string? Notes 
        { 
            get; set;
        }

    }
}
