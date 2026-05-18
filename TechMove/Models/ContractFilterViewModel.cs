using System;
using System.Collections.Generic;

namespace TechMove.Models
{
    public class ContractFilterViewModel
    {
        // Bindable search input variables
        public DateTime? StartDateFrom { get; set; }
        public DateTime? EndDateTo { get; set; }
        public string? SelectedStatus { get; set; }

        // Retain the list of matching client entities to display below the search fields
        public List<Client> FilteredClients { get; set; } = new List<Client>();
    }
}