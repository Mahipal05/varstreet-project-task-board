import { useEffect, useState } from "react";
import {
  formatDateInputValue,
  taskPriorityOptions,
  taskStatusOptions,
} from "../services/taskMetadata";

export default function TaskForm({
  initialValues,
  onSubmit,
  onCancel,
  submitLabel,
}) {
  const [values, setValues] = useState({
    title: "",
    description: "",
    priority: "Medium",
    status: "Todo",
    dueDate: "",
  });
  const [errors, setErrors] = useState({});
  const [isSubmitting, setIsSubmitting] = useState(false);

  useEffect(() => {
    setValues({
      title: initialValues?.title || "",
      description: initialValues?.description || "",
      priority: initialValues?.priority || "Medium",
      status: initialValues?.status || "Todo",
      dueDate: formatDateInputValue(initialValues?.dueDate),
    });
    setErrors({});
  }, [initialValues]);

  function handleChange(event) {
    const { name, value } = event.target;
    setValues((current) => ({
      ...current,
      [name]: value,
    }));
    setErrors((current) => ({
      ...current,
      [name]: undefined,
      request: undefined,
    }));
  }

  async function handleSubmit(event) {
    event.preventDefault();

    const nextErrors = {};

    if (!values.title.trim()) {
      nextErrors.title = ["Task title is required."];
    }

    if (Object.keys(nextErrors).length) {
      setErrors(nextErrors);
      return;
    }

    setIsSubmitting(true);
    const result = await onSubmit({
      title: values.title.trim(),
      description: values.description.trim(),
      priority: values.priority,
      status: values.status,
      dueDate: values.dueDate ? `${values.dueDate}T12:00:00` : null,
    });
    setIsSubmitting(false);

    if (!result?.success) {
      setErrors(result?.errors || { request: [result?.message || "Unable to save task."] });
    }
  }

  return (
    <form className="form-stack" onSubmit={handleSubmit}>
      <label className="field">
        <span className="field__label">Title</span>
        <input
          className="field__input"
          maxLength={150}
          name="title"
          onChange={handleChange}
          placeholder="Add release checklist"
          value={values.title}
        />
        {errors.title ? <span className="field__error">{errors.title[0]}</span> : null}
      </label>

      <label className="field">
        <span className="field__label">Description</span>
        <textarea
          className="field__input field__input--textarea"
          maxLength={1000}
          name="description"
          onChange={handleChange}
          placeholder="Add the context reviewers need."
          value={values.description}
        />
        {errors.description ? (
          <span className="field__error">{errors.description[0]}</span>
        ) : null}
      </label>

      <div className="field-row">
        <label className="field">
          <span className="field__label">Priority</span>
          <select
            className="field__input"
            name="priority"
            onChange={handleChange}
            value={values.priority}
          >
            {taskPriorityOptions.map((option) => (
              <option key={option} value={option}>
                {option}
              </option>
            ))}
          </select>
        </label>

        <label className="field">
          <span className="field__label">Status</span>
          <select
            className="field__input"
            name="status"
            onChange={handleChange}
            value={values.status}
          >
            {taskStatusOptions.map((option) => (
              <option key={option} value={option}>
                {option}
              </option>
            ))}
          </select>
        </label>
      </div>

      <label className="field">
        <span className="field__label">Due date</span>
        <input
          className="field__input"
          name="dueDate"
          onChange={handleChange}
          type="date"
          value={values.dueDate}
        />
        {errors.dueDate ? <span className="field__error">{errors.dueDate[0]}</span> : null}
      </label>

      {errors.request ? <p className="field__error">{errors.request[0]}</p> : null}

      <div className="form-actions">
        {onCancel ? (
          <button className="button button--ghost" onClick={onCancel} type="button">
            Cancel
          </button>
        ) : null}
        <button className="button" disabled={isSubmitting} type="submit">
          {isSubmitting ? "Saving..." : submitLabel}
        </button>
      </div>
    </form>
  );
}
