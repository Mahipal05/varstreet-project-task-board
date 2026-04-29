const API_BASE_URL =
  import.meta.env.VITE_API_BASE_URL?.replace(/\/$/, "") ||
  "http://localhost:5186/api";

export async function apiRequest(path, options = {}) {
  const { body, headers, ...restOptions } = options;
  const requestHeaders = {
    ...(body ? { "Content-Type": "application/json" } : {}),
    ...headers,
  };

  const response = await fetch(`${API_BASE_URL}${path}`, {
    ...restOptions,
    headers: requestHeaders,
    body: body ? JSON.stringify(body) : undefined,
  });

  const contentType = response.headers.get("content-type") || "";
  let payload = null;

  if (response.status !== 204) {
    payload = contentType.includes("application/json")
      ? await response.json()
      : await response.text();
  }

  if (!response.ok) {
    throw normalizeApiError({
      status: response.status,
      message:
        payload?.message ||
        (typeof payload === "string" && payload) ||
        "Something went wrong.",
      errors: payload?.errors || {},
    });
  }

  return payload;
}

export function normalizeApiError(error) {
  if (error?.message && error?.errors !== undefined) {
    return error;
  }

  return {
    status: error?.status || 500,
    message: error?.message || "Something went wrong.",
    errors: error?.errors || {},
  };
}
