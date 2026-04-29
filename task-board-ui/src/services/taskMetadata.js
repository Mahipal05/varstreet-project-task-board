export const taskPriorityOptions = ["Low", "Medium", "High", "Critical"];
export const taskStatusOptions = ["Todo", "InProgress", "Review", "Done"];

export function formatEnumLabel(value) {
  if (!value) {
    return "";
  }

  return value.replace(/([A-Z])/g, " $1").trim();
}

export function formatDate(value) {
  if (!value) {
    return "No due date";
  }

  return new Intl.DateTimeFormat("en-IN", {
    day: "numeric",
    month: "short",
    year: "numeric",
  }).format(new Date(value));
}

export function formatDateInputValue(value) {
  if (!value) {
    return "";
  }

  return value.slice(0, 10);
}

export function isOverdue(value, status) {
  if (!value || status === "Done") {
    return false;
  }

  const today = new Date();
  today.setHours(0, 0, 0, 0);

  return new Date(value) < today;
}
