import { useEffect, useState } from "react";

export default function ProjectForm({
  initialValues,
  onSubmit,
  onCancel,
  submitLabel,
}) {
  const [values, setValues] = useState({
    name: "",
    description: "",
  });
  const [errors, setErrors] = useState({});
  const [isSubmitting, setIsSubmitting] = useState(false);

  useEffect(() => {
    setValues({
      name: initialValues?.name || "",
      description: initialValues?.description || "",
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

    if (!values.name.trim()) {
      nextErrors.name = ["Project name is required."];
    }

    if (Object.keys(nextErrors).length) {
      setErrors(nextErrors);
      return;
    }

    setIsSubmitting(true);
    const result = await onSubmit({
      name: values.name.trim(),
      description: values.description.trim(),
    });
    setIsSubmitting(false);

    if (!result?.success) {
      setErrors(result?.errors || { request: [result?.message || "Unable to save project."] });
    }
  }

  return (
    <form className="form-stack" onSubmit={handleSubmit}>
      <label className="field">
        <span className="field__label">Project name</span>
        <input
          className="field__input"
          maxLength={100}
          name="name"
          onChange={handleChange}
          placeholder="Launch readiness"
          value={values.name}
        />
        {errors.name ? <span className="field__error">{errors.name[0]}</span> : null}
      </label>

      <label className="field">
        <span className="field__label">Description</span>
        <textarea
          className="field__input field__input--textarea"
          maxLength={300}
          name="description"
          onChange={handleChange}
          placeholder="Briefly describe the project goal."
          value={values.description}
        />
        {errors.description ? (
          <span className="field__error">{errors.description[0]}</span>
        ) : null}
      </label>

      {errors.request ? <p className="field__error">{errors.request[0]}</p> : null}

      <div className="form-actions">
        <button className="button button--ghost" onClick={onCancel} type="button">
          Cancel
        </button>
        <button className="button" disabled={isSubmitting} type="submit">
          {isSubmitting ? "Saving..." : submitLabel}
        </button>
      </div>
    </form>
  );
}
