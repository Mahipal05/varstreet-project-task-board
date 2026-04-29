import { useEffect, useState } from "react";
import { useParams } from "react-router-dom";
import ErrorMessage from "../components/ErrorMessage";
import LoadingSpinner from "../components/LoadingSpinner";
import Modal from "../components/Modal";
import Pagination from "../components/Pagination";
import TaskCard from "../components/TaskCard";
import TaskForm from "../components/TaskForm";
import { useNotifications } from "../context/NotificationContext";
import { useApi } from "../hooks/useApi";
import { taskBoardApi } from "../services/taskBoardApi";
import {
  formatEnumLabel,
  taskPriorityOptions,
  taskStatusOptions,
} from "../services/taskMetadata";

const defaultFilters = {
  status: "",
  priority: "",
  sortBy: "createdAt",
  sortDir: "desc",
  page: 1,
  pageSize: 10,
};

export default function ProjectBoardPage() {
  const { projectId } = useParams();
  const projectApi = useApi(null);
  const tasksApi = useApi({
    data: [],
    page: 1,
    totalPages: 0,
    totalCount: 0,
    pageSize: 10,
  });
  const { pushNotification } = useNotifications();
  const [filters, setFilters] = useState(defaultFilters);
  const [taskModal, setTaskModal] = useState({
    open: false,
    task: null,
  });

  async function loadProject() {
    await projectApi.execute(() => taskBoardApi.getProject(projectId));
  }

  async function loadTasks(nextFilters = filters) {
    await tasksApi.execute(() => taskBoardApi.getProjectTasks(projectId, nextFilters));
  }

  useEffect(() => {
    loadProject().catch(() => {});
  }, [projectId]);

  useEffect(() => {
    loadTasks(filters).catch(() => {});
  }, [
    projectId,
    filters.page,
    filters.pageSize,
    filters.priority,
    filters.sortBy,
    filters.sortDir,
    filters.status,
  ]);

  function updateFilter(name, value) {
    setFilters((current) => ({
      ...current,
      [name]: value,
      page: name === "page" ? value : 1,
    }));
  }

  async function handleTaskSubmit(values) {
    try {
      if (taskModal.task) {
        await taskBoardApi.updateTask(taskModal.task.id, values);
        pushNotification("Task updated successfully.");
      } else {
        await taskBoardApi.createTask(projectId, values);
        pushNotification("Task created successfully.");
      }

      setTaskModal({ open: false, task: null });
      await Promise.all([loadProject(), loadTasks()]);
      return { success: true };
    } catch (error) {
      return error;
    }
  }

  async function handleDeleteTask(task) {
    if (!window.confirm(`Delete "${task.title}" and its comments?`)) {
      return;
    }

    try {
      await taskBoardApi.deleteTask(task.id);
      pushNotification("Task deleted successfully.");
      await Promise.all([loadProject(), loadTasks()]);
    } catch (error) {
      pushNotification(error.message, "error");
    }
  }

  if (
    ((!projectApi.hasExecuted || projectApi.loading) && !projectApi.data) ||
    ((!tasksApi.hasExecuted || tasksApi.loading) && !tasksApi.data.data)
  ) {
    return <LoadingSpinner label="Loading task board..." />;
  }

  if (projectApi.error && !projectApi.data) {
    return (
      <ErrorMessage
        message={projectApi.error.message}
        onRetry={() => loadProject().catch(() => {})}
      />
    );
  }

  if (!projectApi.data) {
    return <LoadingSpinner label="Loading task board..." />;
  }

  const project = projectApi.data;
  const taskPage = tasksApi.data;

  return (
    <section className="page-stack">
      <div className="section-heading">
        <div>
          <p className="eyebrow">Task board</p>
          <h2>{project.name}</h2>
          <p className="muted-copy">
            {project.description || "No project description available yet."}
          </p>
        </div>
        <button
          className="button"
          onClick={() => setTaskModal({ open: true, task: null })}
          type="button"
        >
          Add task
        </button>
      </div>

      <div className="stats-grid">
        <article className="stat-card">
          <span>Todo</span>
          <strong>{project.taskCounts.todo}</strong>
        </article>
        <article className="stat-card">
          <span>In progress</span>
          <strong>{project.taskCounts.inProgress}</strong>
        </article>
        <article className="stat-card">
          <span>Review</span>
          <strong>{project.taskCounts.review}</strong>
        </article>
        <article className="stat-card">
          <span>Done</span>
          <strong>{project.taskCounts.done}</strong>
        </article>
      </div>

      <article className="card">
        <div className="filters-grid">
          <label className="field">
            <span className="field__label">Status</span>
            <select
              className="field__input"
              onChange={(event) => updateFilter("status", event.target.value)}
              value={filters.status}
            >
              <option value="">All statuses</option>
              {taskStatusOptions.map((status) => (
                <option key={status} value={status}>
                  {formatEnumLabel(status)}
                </option>
              ))}
            </select>
          </label>

          <label className="field">
            <span className="field__label">Priority</span>
            <select
              className="field__input"
              onChange={(event) => updateFilter("priority", event.target.value)}
              value={filters.priority}
            >
              <option value="">All priorities</option>
              {taskPriorityOptions.map((priority) => (
                <option key={priority} value={priority}>
                  {priority}
                </option>
              ))}
            </select>
          </label>

          <label className="field">
            <span className="field__label">Sort by</span>
            <select
              className="field__input"
              onChange={(event) => updateFilter("sortBy", event.target.value)}
              value={filters.sortBy}
            >
              <option value="createdAt">Created at</option>
              <option value="dueDate">Due date</option>
              <option value="priority">Priority</option>
            </select>
          </label>

          <label className="field">
            <span className="field__label">Direction</span>
            <select
              className="field__input"
              onChange={(event) => updateFilter("sortDir", event.target.value)}
              value={filters.sortDir}
            >
              <option value="desc">Descending</option>
              <option value="asc">Ascending</option>
            </select>
          </label>
        </div>
      </article>

      {tasksApi.error && !taskPage.data.length ? (
        <ErrorMessage
          message={tasksApi.error.message}
          onRetry={() => loadTasks().catch(() => {})}
        />
      ) : null}

      <div className="cards-grid">
        {taskPage.data.map((task) => (
          <TaskCard
            key={task.id}
            onDelete={handleDeleteTask}
            onEdit={(selectedTask) => setTaskModal({ open: true, task: selectedTask })}
            task={task}
          />
        ))}
      </div>

      {!taskPage.data.length && !tasksApi.loading ? (
        <article className="card empty-card">
          <h3>No tasks match these filters</h3>
          <p>Adjust the filters or add a new task to populate this board.</p>
        </article>
      ) : null}

      <Pagination
        onChange={(page) => updateFilter("page", page)}
        page={taskPage.page}
        totalPages={taskPage.totalPages}
      />

      {taskModal.open ? (
        <Modal
          onClose={() => setTaskModal({ open: false, task: null })}
          title={taskModal.task ? "Edit task" : "Create task"}
        >
          <TaskForm
            initialValues={taskModal.task}
            onCancel={() => setTaskModal({ open: false, task: null })}
            onSubmit={handleTaskSubmit}
            submitLabel={taskModal.task ? "Update task" : "Create task"}
          />
        </Modal>
      ) : null}
    </section>
  );
}
