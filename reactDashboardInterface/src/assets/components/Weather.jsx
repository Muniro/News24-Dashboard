import { useState, useEffect } from "react"
import weatherSprite from "../weather/realistic-weather-icons-set/weather.png"
import "./Weather.css"

const weatherPositions = {
  sleet: "0px 0px",
  sunny: "-200px 0px",
  storm: "-400px 0px",
  partlyCloudy: "0px -200px",
  rainy: "-200px -200px",
  cloudy: "-400px -200px",
  snow: "0px -400px",
  tornado: "-200px -400px",
  foggy: "-400px -400px"
}

const Weather = () => {
  const [weather, setWeather] = useState(null)
  const [error, setError] = useState(null)

  useEffect(() => {
    const controller = new AbortController()

    const loadWeather = async () => {
      try {
        const response = await fetch("http://localhost:5008/api/weather", { signal: controller.signal })

        if (!response.ok) {
          throw new Error("Unable to retrieve weather")
        }

        const data = await response.json()
        setWeather(data)
        setError(null)
      } catch (err) {
        if (err.name !== "AbortError") {
          setError(err.message)
        }
      }
    }

    loadWeather()

    return () => controller.abort()
  }, [])

  if (error) return <p>{error}</p>
  if (!weather) return <p>Loading weather...</p>

  return (
    <div className="weather-card">
      <div
        className="weather-graphic"
        style={{
          backgroundImage: `url(${weatherSprite})`,
          backgroundPosition: weatherPositions[weather.condition] ?? weatherPositions.cloudy
        }}
      />

      <div className="weather-content">
        <h2>Weather</h2>
        <h3>{weather.location}</h3>

        <div className="weather-temperature">{weather.temperature}°C</div>

        <p>{weather.description}</p>
      </div>
    </div>
  )
}

export default Weather
