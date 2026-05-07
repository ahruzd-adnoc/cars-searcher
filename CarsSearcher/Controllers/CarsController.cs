using Microsoft.AspNetCore.Mvc;

namespace CarsSearcher.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CarsController : ControllerBase
    {
        [HttpGet(Name = "GetCars")]
        public IEnumerable<Car> Get()
        {
            return
            [
                new Car { Id = 1, Make = "Toyota", Model = "Camry", Year = 2022 },
                new Car { Id = 2, Make = "Honda", Model = "Accord", Year = 2021 },
                new Car { Id = 3, Make = "Ford", Model = "Mustang", Year = 2023 },
                new Car { Id = 4, Make = "BMW", Model = "3 Series", Year = 2022 },
                new Car { Id = 5, Make = "Tesla", Model = "Model 3", Year = 2023 }
            ];
        }
    }
}
