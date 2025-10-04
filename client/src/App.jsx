// src/App.jsx
import styles from './App.module.css'; // Import the CSS module

function App() {
  return (
    // Use the imported styles like an object
    <div className={styles.container}>
      <h1 className={styles.title}>
        Tata 1mg Clone
      </h1>
      <p className={styles.subtitle}>
        Frontend is up and running with standard CSS!
      </p>
    </div>
  )
}

export default App