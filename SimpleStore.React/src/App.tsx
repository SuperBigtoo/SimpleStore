import { useState, useEffect } from 'react'
import { getProducts } from './clients/ProductsClient';
import type { ProductSummary } from './models/Product';

function App() {
  const [products, setProducts] = useState<ProductSummary[]>([]);
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    getProducts()
      .then(setProducts)
      .catch((error: unknown) => {
        setError(error instanceof Error ? error.message : 'Could not load products');
      }).finally(() => setLoading(false));
  }, []);

  if (loading) {
    return <main className="container mt-4">Loading products....</main>;
  }

  if (error) {
    return <main className="container mt-4 text-danger">{error}</main>;
  }

  return (
    <main className="container mt-4">
      <h1>SimpleStore</h1>

      {products.length === 0 ? (
        <p>No products found.</p>
      ) : (
        <table className="table table-striped">
          <thead>
            <tr>
              <th>Name</th>
              <th>Tag</th>
              <th>Price</th>
              <th>Release Date</th>
            </tr>
          </thead>
          <tbody>
            {products.map((product) => (
              <tr key={product.id}>
                  <td>{product.name}</td>
                  <td>{product.tag}</td>
                  <td>{product.price.toFixed(2)}</td>
                  <td>{product.releaseDate}</td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </main>
  );
}

export default App
