import { useEffect } from "react";
import { Link } from "react-router-dom";
import ErrorMessage from "../components/ErrorMessage";
import LoadingSpinner from "../components/LoadingSpinner";
import PriorityBadge from "../components/PriorityBadge";
import StatusPill from "../components/StatusPill";
import { useApi } from "../hooks/useApi";
import { taskBoardApi } from "../services/taskBoardApi";
import { formatDate } from "../services/taskMetadata";

export default function DashboardPage() {
  const dashboardApi = useApi(null);

  async function loadDashboard() {
    await dashboardApi.execute(() => taskBoardApi.getDashboard());
  }

  useEffect(() => {
    loadDashboard().catch(() => {});
  }, []);

  if ((!dashboardApi.hasExecuted || dashboardApi.loading) && !dashboardApi.data) {
    return <LoadingSpinner label="Loading dashboard..." />;
  }

  if (dashboardApi.error && !dashboardApi.data) {
    return (
      <ErrorMessage
        message={dashboardApi.error.message}
        onRetry={() => loadDashboard().catch(() => {})}
      />
    );
  }

  if (!dashboardApi.data) {
    return <LoadingSpinner label="Loading dashboard..." />;
  }

  const summary = dashboardApi.data;

  return (
    <section className="page-stack">
      <div className="hero-card">
        <div>
          <p className="eyebrow">Overview</p>
          <h2>Delivery health at a glance</h2>
          <p className="hero-card__copy">
            Track how work is moving across projects, spot overdue items early,
            and jump directly into the tasks that need attention next.
          </p>
        </div>
        <Link className="button" to="/projects">
          Manage projects
        </Link>
      </div>

      <div className="stats-grid">
        <article className="stat-card">
          <span>Total projects</span>
          <strong>{summary.totalProjects}</strong>
        </article>
        <article className="stat-card">
          <span>Total tasks</span>
          <strong>{summary.totalTasks}</strong>
        </article>
        <article className="stat-card stat-card--alert">
          <span>Overdue tasks</span>
          <strong>{summary.overdueCount}</strong>
        </article>
        <article className="stat-card">
          <span>Due within 7 days</span>
          <strong>{summary.dueWithin7DaysCount}</strong>
        </article>
      </div>

      <div className="two-column-grid">
        <article className="card">
          <div className="section-heading">
            <div>
              <p className="eyebrow eyebrow--muted">Task status</p>
              <h3>Progress breakdown</h3>
            </div>
          </div>

          <div className="progress-stack">
            {[
              { label: "Todo", value: summary.tasksByStatus.todo },
              { label: "In Progress", value: summary.tasksByStatus.inProgress },
              { label: "Review", value: summary.tasksByStatus.review },
              { label: "Done", value: summary.tasksByStatus.done },
            ].map((item) => {
              const percent = summary.totalTasks
                ? Math.round((item.value / summary.totalTasks) * 100)
                : 0;

              return (
                <div className="progress-row" key={item.label}>
                  <div className="progress-row__meta">
                    <span>{item.label}</span>
                    <span>
                      {item.value} tasks - {percent}%
                    </span>
                  </div>
                  <div className="progress-track">
                    <div className="progress-fill" style={{ width: `${percent}%` }} />
                  </div>
                </div>
              );
            })}
          </div>
        </article>

        <article className="card">
          <div className="section-heading">
            <div>
              <p className="eyebrow eyebrow--muted">Upcoming</p>
              <h3>Due soon</h3>
            </div>
          </div>

          {summary.upcomingTasks.length ? (
            <div className="list-stack">
              {summary.upcomingTasks.map((task) => (
                <Link className="list-item" key={task.id} to={`/tasks/${task.id}`}>
                  <div className="list-item__content">
                    <div className="list-item__header">
                      <strong>{task.title}</strong>
                      <PriorityBadge priority={task.priority} />
                    </div>
                    <p>
                      {task.projectName} - Due {formatDate(task.dueDate)}
                    </p>
                  </div>
                  <StatusPill status={task.status} />
                </Link>
              ))}
            </div>
          ) : (
            <p className="muted-copy">No upcoming tasks due in the next seven days.</p>
          )}
        </article>
      </div>
    </section>
  );
}
