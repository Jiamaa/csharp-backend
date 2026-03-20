using Newtonsoft.Json;

public class Cars
{
    [JsonProperty("Company Names")]
    public string CompanyName { get; set; } = string.Empty;

    [JsonProperty("Cars Names")]
    public string CarName { get; set; } = string.Empty;

    [JsonProperty("Engines")]
    public string Engines { get; set; } = string.Empty;

    [JsonProperty("CC/Battery Capacity")]
    public string BatteryCapacity { get; set; } = string.Empty;

    [JsonProperty("HorsePower")]
    public string HorsePower { get; set; } = string.Empty;

    [JsonProperty("Total Speed")]
    public string TotalSpeed { get; set; } = string.Empty;

    [JsonProperty("Performance(0 - 100 )KM/H")]
    public string Performance { get; set; } = string.Empty;

    [JsonProperty("Cars Prices")]
    public string CarPrice { get; set; } = string.Empty;

    [JsonProperty("Fuel Types")]
    public string FuelType { get; set; } = string.Empty;

    [JsonProperty("Seats")]
    public string Seats { get; set; } = string.Empty;

    [JsonProperty("Torque")]
    public string Torque { get; set; } = string.Empty;
}