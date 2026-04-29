import { Link } from "react-router-dom";

export default function NotFoundPage() {
  return (
    <section className="page-stack">
      <article className="card empty-card">
        <h2>Page not found</h2>
        <p>The page you requested does not exist in this task board.</p>
        <Link className="button" to="/">
          Go to dashboard
        </Link>
      </article>
    </section>
  );
}
