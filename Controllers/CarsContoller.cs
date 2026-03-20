using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

[Route("api/[controller]")]
[ApiController]
public class CarsController : ControllerBase
{
    [HttpGet]
    public ActionResult<List<Cars>> GetCars()
    {
        var cars = JsonFileHelper.ReadCarsFromJson<Cars>();
        return Ok(cars);
    }

    [HttpGet("{companyName}")]
    public ActionResult<List<Cars>> Get(string companyName)
    {
        var cars = JsonFileHelper.ReadCarsFromJson<Cars>();
        var filteredCars = cars.Where(c => c.CompanyName.ToLower() == companyName.ToLower()).ToList();
        if (filteredCars.Count == 0)
        {
            return NotFound($"No cars found for company: {companyName}");
        }
        return Ok(filteredCars);
    }

    [HttpPost]
    public ActionResult<Cars> AddCar([FromBody] Cars newCar)
    {
        var cars = JsonFileHelper.ReadCarsFromJson<Cars>();
        cars.Add(newCar);
        JsonFileHelper.WriteCarsToJson(cars);
        return CreatedAtAction(nameof(Get), new { companyName = newCar.CompanyName }, newCar);
    }

    [HttpPut("{companyName}/{carName}")]
    public ActionResult UpdateCar(string companyName, string carName, [FromBody] Cars updatedCar)
    {
        var cars = JsonFileHelper.ReadCarsFromJson<Cars>();
        var carToUpdate = cars.FirstOrDefault(c =>
            c.CompanyName.Equals(companyName, StringComparison.OrdinalIgnoreCase) &&
            c.CarName.Equals(carName, StringComparison.OrdinalIgnoreCase));
        if (carToUpdate == null)
        {
            return NotFound($"No car found for company '{companyName}' with name '{carName}'");
        }

        // Update all fields from request body
        carToUpdate.CompanyName = updatedCar.CompanyName;
        carToUpdate.CarName = updatedCar.CarName;
        carToUpdate.Engines = updatedCar.Engines;
        carToUpdate.BatteryCapacity = updatedCar.BatteryCapacity;
        carToUpdate.HorsePower = updatedCar.HorsePower;
        carToUpdate.TotalSpeed = updatedCar.TotalSpeed;
        carToUpdate.Performance = updatedCar.Performance;
        carToUpdate.CarPrice = updatedCar.CarPrice;
        carToUpdate.FuelType = updatedCar.FuelType;
        carToUpdate.Seats = updatedCar.Seats;
        carToUpdate.Torque = updatedCar.Torque;

        JsonFileHelper.WriteCarsToJson(cars);
        return Ok(carToUpdate);
    }

    [HttpDelete("{companyName}/{carName}")]
    public ActionResult DeleteCar(string companyName, string carName)
    {
        var cars = JsonFileHelper.ReadCarsFromJson<Cars>();
        var carToDelete = cars.FirstOrDefault(c =>
            c.CompanyName.Equals(companyName, StringComparison.OrdinalIgnoreCase) &&
            c.CarName.Equals(carName, StringComparison.OrdinalIgnoreCase));

        if (carToDelete == null)
        {
            return NotFound($"No car found for company '{companyName}' with name '{carName}'");
        }
        cars.Remove(carToDelete);
        JsonFileHelper.WriteCarsToJson(cars);
        return Ok();
    }
}