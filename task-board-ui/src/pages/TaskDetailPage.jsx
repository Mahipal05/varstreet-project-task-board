import { useEffect } from "react";
import { Link, useNavigate, useParams } from "react-router-dom";
import CommentForm from "../components/CommentForm";
import ErrorMessage from "../components/ErrorMessage";
import LoadingSpinner from "../components/LoadingSpinner";
import PriorityBadge from "../components/PriorityBadge";
import StatusPill from "../components/StatusPill";
import TaskForm from "../components/TaskForm";
import { useNotifications } from "../context/NotificationContext";
import { useApi } from "../hooks/useApi";
import { taskBoardApi } from "../services/taskBoardApi";
import { formatDate } from "../services/taskMetadata";

export default function TaskDetailPage() {
  const { taskId } = useParams();
  const navigate = useNavigate();
  const { pushNotification } = useNotifications();
  const taskApi = useApi(null);

  async function loadTask() {
    await taskApi.execute(() => taskBoardApi.getTask(taskId));
  }

  useEffect(() => {
    loadTask().catch(() => {});
  }, [taskId]);

  async function handleTaskSubmit(values) {
    try {
      await taskBoardApi.updateTask(taskId, values);
      pushNotification("Task updated successfully.");
      await loadTask();
      return { success: true };
    } catch (error) {
      return error;
    }
  }

  async function handleDeleteTask() {
    if (!window.confirm(`Delete "${taskApi.data.title}" and its comments?`)) {
      return;
    }

    try {
      await taskBoardApi.deleteTask(taskId);
      pushNotification("Task deleted successfully.");
      navigate(`/projects/${taskApi.data.projectId}`);
    } catch (error) {
      pushNotification(error.message, "error");
    }
  }

  async function handleCommentSubmit(values) {
    try {
      await taskBoardApi.createComment(taskId, values);
      pushNotification("Comment added successfully.");
      await loadTask();
      return { success: true };
    } catch (error) {
      return error;
    }
  }

  async function handleDeleteComment(commentId) {
    if (!window.confirm("Delete this comment?")) {
      return;
    }

    try {
      await taskBoardApi.deleteComment(commentId);
      pushNotification("Comment deleted successfully.");
      await loadTask();
    } catch (error) {
      pushNotification(error.message, "error");
    }
  }

  if ((!taskApi.hasExecuted || taskApi.loading) && !taskApi.data) {
    return <LoadingSpinner label="Loading task details..." />;
  }

  if (taskApi.error && !taskApi.data) {
    return (
      <ErrorMessage
        message={taskApi.error.message}
        onRetry={() => loadTask().catch(() => {})}
      />
    );
  }

  if (!taskApi.data) {
    return <LoadingSpinner label="Loading task details..." />;
  }

  const task = taskApi.data;

  return (
    <section className="page-stack">
      <div className="section-heading">
        <div>
          <p className="eyebrow">Task detail</p>
          <h2>{task.title}</h2>
          <p className="muted-copy">
            <Link className="text-link" to={`/projects/${task.projectId}`}>
              Back to {task.projectName}
            </Link>
          </p>
        </div>
        <button className="button button--danger" onClick={handleDeleteTask} type="button">
          Delete task
        </button>
      </div>

      <article className="card">
        <div className="detail-banner">
          <div className="detail-banner__group">
            <PriorityBadge priority={task.priority} />
            <StatusPill status={task.status} />
          </div>
          <span className="detail-banner__meta">Due {formatDate(task.dueDate)}</span>
        </div>
      </article>

      <div className="two-column-grid">
        <article className="card">
          <div className="section-heading">
            <div>
              <p className="eyebrow eyebrow--muted">Edit task</p>
              <h3>Update details</h3>
            </div>
          </div>
          <TaskForm
            initialValues={task}
            onSubmit={handleTaskSubmit}
            submitLabel="Save changes"
          />
        </article>

        <article className="card">
          <div className="section-heading">
            <div>
              <p className="eyebrow eyebrow--muted">Comments</p>
              <h3>Conversation</h3>
            </div>
          </div>

          <CommentForm onSubmit={handleCommentSubmit} />

          <div className="list-stack">
            {task.comments.map((comment) => (
              <div className="comment-card" key={comment.id}>
                <div className="comment-card__header">
                  <div>
                    <strong>{comment.author}</strong>
                    <p>{formatDate(comment.createdAt)}</p>
                  </div>
                  <button
                    className="button button--ghost"
                    onClick={() => handleDeleteComment(comment.id)}
                    type="button"
                  >
                    Delete
                  </button>
                </div>
                <p>{comment.body}</p>
              </div>
            ))}
          </div>

          {!task.comments.length ? (
            <p className="muted-copy">No comments yet. Start the conversation here.</p>
          ) : null}
        </article>
      </div>
    </section>
  );
}
