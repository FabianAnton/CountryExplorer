namespace CountryExplorer.Models
{
    public class Country
    {
        public string Name { get; set; } = "";
        public string Capital { get; set; } = "";
        public string Region { get; set; } = "";
        public long? Population { get; set; }
        public double? Area { get; set; }
        public string Flag { get; set; } = "";

        public double? PopulationDensity
        {
            get
            {
                if (Area == null || Area <= 0 || Population == null)
                {
                    return null;
                }

                return Population.Value / Area.Value;
            }
        }
    }
}
