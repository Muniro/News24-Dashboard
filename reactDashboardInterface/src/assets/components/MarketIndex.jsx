import { useState, useEffect } from "react"
import "./MarketIndex.css"

const MarketIndex = () => {
  const [market, setMarket] = useState(null)
  const [error, setError] = useState(null)

  useEffect(() => {
    const controller = new AbortController()

    const loadMarket = async () => {
      try {
        const response = await fetch(`${import.meta.env.VITE_API_BASE_URL}/api/market/ftse100`, { signal: controller.signal })

        if (!response.ok) {
          throw new Error("Unable to retrieve market data")
        }

        setMarket(await response.json())
      } catch (err) {
        if (err.name !== "AbortError") {
          setError(err.message)
        }
      }
    }

    loadMarket()

    return () => controller.abort()
  }, [])

  const formatNumber = value =>
    value.toLocaleString("en-GB", {
      minimumFractionDigits: 2,
      maximumFractionDigits: 2
    })

  if (error) return <p>{error}</p>
  if (!market) return <p>Loading market data...</p>

  const direction = market.change > 0 ? "positive" : market.change < 0 ? "negative" : "neutral"

  const arrow = market.change > 0 ? "▲" : market.change < 0 ? "▼" : "—"

  return (
    <div className="market-card">
      <div className="market-header">
        <h2>{market.name}</h2>
        <span>London Stock Exchange</span>
      </div>

      <div className="market-value">{formatNumber(market.value)}</div>

      <div className={`market-change ${direction}`}>
        {arrow} {formatNumber(market.change)} ({formatNumber(market.changePercentage)}%)
      </div>

      <div className="market-details">
        <div>
          <span>Open</span>
          <strong>{formatNumber(market.open)}</strong>
        </div>

        <div>
          <span>Previous close</span>
          <strong>{formatNumber(market.previousClose)}</strong>
        </div>

        <div>
          <span>Day high</span>
          <strong className="positive">{formatNumber(market.high)}</strong>
        </div>

        <div>
          <span>Day low</span>
          <strong className="negative">{formatNumber(market.low)}</strong>
        </div>
      </div>

      <div className="market-footer">
        Updated:{" "}
        {new Date(market.lastUpdated).toLocaleTimeString("en-GB", {
          timeZone: "Europe/London"
        })}{" "}
        UK time
      </div>
    </div>
  )
}

export default MarketIndex
