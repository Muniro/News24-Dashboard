import Weather from "./assets/components/Weather.jsx"
import MarketIndex from "./assets/components/MarketIndex.jsx"
import "./App.css"

function App() {
  return (
    <main className="dashboard">
      <header className="dashboard-header">
        <h1>News24 Dashboard</h1>
        <p>Weather, Markets and Latest News</p>
      </header>

      <div className="dashboard-grid">
        <section className="dashboard-weather">
          <Weather />
        </section>

        <section className="dashboard-market">
          <MarketIndex />
        </section>

        <section className="dashboard-news">
          <h2>Latest news</h2>
          <p>UK news</p>
          <p>Technology news</p>
          <p>Business and financial news</p>
        </section>
      </div>
    </main>
  )
}

export default App
