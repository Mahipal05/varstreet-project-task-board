export default function ErrorMessage({ message, onRetry }) {
  return (
    <div className="error-message" role="alert">
      <div>
        <strong>Something needs attention.</strong>
        <p>{message}</p>
      </div>
      {onRetry ? (
        <button className="button button--ghost" onClick={onRetry} type="button">
          Try again
        </button>
      ) : null}
    </div>
  );
}
