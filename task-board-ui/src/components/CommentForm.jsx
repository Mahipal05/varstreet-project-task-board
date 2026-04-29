import { useState } from "react";

export default function CommentForm({ onSubmit }) {
  const [values, setValues] = useState({
    author: "",
    body: "",
  });
  const [errors, setErrors] = useState({});
  const [isSubmitting, setIsSubmitting] = useState(false);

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

    if (!values.author.trim()) {
      nextErrors.author = ["Author is required."];
    }

    if (!values.body.trim()) {
      nextErrors.body = ["Comment body is required."];
    }

    if (Object.keys(nextErrors).length) {
      setErrors(nextErrors);
      return;
    }

    setIsSubmitting(true);
    const result = await onSubmit({
      author: values.author.trim(),
      body: values.body.trim(),
    });
    setIsSubmitting(false);

    if (!result?.success) {
      setErrors(result?.errors || { request: [result?.message || "Unable to add comment."] });
      return;
    }

    setValues({
      author: "",
      body: "",
    });
    setErrors({});
  }

  return (
    <form className="form-stack comment-form" onSubmit={handleSubmit}>
      <div className="field-row">
        <label className="field">
          <span className="field__label">Author</span>
          <input
            className="field__input"
            maxLength={50}
            name="author"
            onChange={handleChange}
            placeholder="Your name"
            value={values.author}
          />
          {errors.author ? <span className="field__error">{errors.author[0]}</span> : null}
        </label>
      </div>

      <label className="field">
        <span className="field__label">Comment</span>
        <textarea
          className="field__input field__input--textarea"
          maxLength={500}
          name="body"
          onChange={handleChange}
          placeholder="Add context, feedback, or a status note."
          value={values.body}
        />
        {errors.body ? <span className="field__error">{errors.body[0]}</span> : null}
      </label>

      {errors.request ? <p className="field__error">{errors.request[0]}</p> : null}

      <div className="form-actions">
        <button className="button" disabled={isSubmitting} type="submit">
          {isSubmitting ? "Posting..." : "Add comment"}
        </button>
      </div>
    </form>
  );
}
