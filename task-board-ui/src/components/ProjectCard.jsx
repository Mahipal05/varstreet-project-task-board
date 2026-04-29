import { Link } from "react-router-dom";

export default function ProjectCard({ project, onEdit, onDelete }) {
  return (
    <article className="card project-card">
      <div className="project-card__body">
        <div>
          <p className="eyebrow eyebrow--muted">Project</p>
          <h3>{project.name}</h3>
        </div>
        <p className="project-card__description">
          {project.description || "No description provided yet."}
        </p>

        <div className="project-card__summary">
          <span>{project.taskCounts.todo} Todo</span>
          <span>{project.taskCounts.inProgress} In Progress</span>
          <span>{project.taskCounts.review} Review</span>
          <span>{project.taskCounts.done} Done</span>
        </div>
      </div>

      <div className="card-actions">
        <Link className="button" to={`/projects/${project.id}`}>
          Open board
        </Link>
        <button className="button button--ghost" onClick={() => onEdit(project)} type="button">
          Edit
        </button>
        <button className="button button--danger" onClick={() => onDelete(project)} type="button">
          Delete
        </button>
      </div>
    </article>
  );
}
