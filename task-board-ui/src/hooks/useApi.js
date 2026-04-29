import { useState } from "react";
import { normalizeApiError } from "../services/apiClient";

export function useApi(initialData = null) {
  const [data, setData] = useState(initialData);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState(null);
  const [hasExecuted, setHasExecuted] = useState(false);

  async function execute(request) {
    setHasExecuted(true);
    setLoading(true);
    setError(null);

    try {
      const result = await request();
      setData(result);
      return result;
    } catch (requestError) {
      const normalizedError = normalizeApiError(requestError);
      setError(normalizedError);
      throw normalizedError;
    } finally {
      setLoading(false);
    }
  }

  return {
    data,
    setData,
    loading,
    error,
    hasExecuted,
    execute,
    clearError: () => setError(null),
  };
}
