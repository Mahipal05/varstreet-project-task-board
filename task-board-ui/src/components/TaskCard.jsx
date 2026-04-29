import { Link } from "react-router-dom";
import { formatDate, isOverdue } from "../services/taskMetadata";
import PriorityBadge from "./PriorityBadge";
import StatusPill from "./StatusPill";

export default function TaskCard({ task, onEdit, onDelete }) {
  const overdue = isOverdue(task.dueDate, task.status);

  return (
    <article className="card task-card">
      <Link className="task-card__content" to={`/tasks/${task.id}`}>
        <div className="task-card__header">
          <div>
            <p className="eyebrow eyebrow--muted">Task</p>
            <h3>{task.title}</h3>
          </div>
          <div className="task-card__badges">
            <PriorityBadge priority={task.priority} />
            <StatusPill status={task.status} />
          </div>
        </div>

        <p className="task-card__description">
          {task.description || "No description added yet."}
        </p>

        <div className="task-card__meta">
          <span className={overdue ? "task-card__meta-item task-card__meta-item--danger" : "task-card__meta-item"}>
            Due {formatDate(task.dueDate)}
          </span>
          <span className="task-card__meta-item">{task.commentCount} comments</span>
        </div>
      </Link>

      <div className="card-actions">
        <button className="button button--ghost" onClick={() => onEdit(task)} type="button">
          Edit
        </button>
        <button className="button button--danger" onClick={() => onDelete(task)} type="button">
          Delete
        </button>
      </div>
    </article>
  );
}
