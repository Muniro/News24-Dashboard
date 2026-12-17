using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace News24.Services
{
    public interface IWeatherService
    {
       public  Task<WeatherDto> GetWeatherAsync(
        CancellationToken cancellationToken);
    }
}