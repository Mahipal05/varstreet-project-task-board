import { useEffect, useState } from "react";
import ErrorMessage from "../components/ErrorMessage";
import LoadingSpinner from "../components/LoadingSpinner";
import Modal from "../components/Modal";
import ProjectCard from "../components/ProjectCard";
import ProjectForm from "../components/ProjectForm";
import { useNotifications } from "../context/NotificationContext";
import { useApi } from "../hooks/useApi";
import { taskBoardApi } from "../services/taskBoardApi";

export default function ProjectsPage() {
  const projectsApi = useApi([]);
  const { pushNotification } = useNotifications();
  const [projectModal, setProjectModal] = useState({
    open: false,
    project: null,
  });

  async function loadProjects() {
    await projectsApi.execute(() => taskBoardApi.getProjects());
  }

  useEffect(() => {
    loadProjects().catch(() => {});
  }, []);

  async function handleProjectSubmit(values) {
    try {
      if (projectModal.project) {
        await taskBoardApi.updateProject(projectModal.project.id, values);
        pushNotification("Project updated successfully.");
      } else {
        await taskBoardApi.createProject(values);
        pushNotification("Project created successfully.");
      }

      setProjectModal({ open: false, project: null });
      await loadProjects();
      return { success: true };
    } catch (error) {
      return error;
    }
  }

  async function handleDeleteProject(project) {
    if (!window.confirm(`Delete "${project.name}" and all associated tasks/comments?`)) {
      return;
    }

    try {
      await taskBoardApi.deleteProject(project.id);
      pushNotification("Project deleted successfully.");
      await loadProjects();
    } catch (error) {
      pushNotification(error.message, "error");
    }
  }

  return (
    <section className="page-stack">
      <div className="section-heading">
        <div>
          <p className="eyebrow">Projects</p>
          <h2>Organize work by initiative</h2>
        </div>
        <button
          className="button"
          onClick={() => setProjectModal({ open: true, project: null })}
          type="button"
        >
          New project
        </button>
      </div>

      {(!projectsApi.hasExecuted || projectsApi.loading) && !projectsApi.data.length ? (
        <LoadingSpinner label="Loading projects..." />
      ) : null}

      {projectsApi.error && !projectsApi.data.length ? (
        <ErrorMessage
          message={projectsApi.error.message}
          onRetry={() => loadProjects().catch(() => {})}
        />
      ) : null}

      {projectsApi.data.length ? (
        <div className="cards-grid">
          {projectsApi.data.map((project) => (
            <ProjectCard
              key={project.id}
              onDelete={handleDeleteProject}
              onEdit={(selectedProject) =>
                setProjectModal({ open: true, project: selectedProject })
              }
              project={project}
            />
          ))}
        </div>
      ) : null}

      {!projectsApi.loading &&
      projectsApi.hasExecuted &&
      !projectsApi.data.length &&
      !projectsApi.error ? (
        <article className="card empty-card">
          <h3>No projects yet</h3>
          <p>Create your first project to start organizing tasks and comments.</p>
        </article>
      ) : null}

      {projectModal.open ? (
        <Modal
          onClose={() => setProjectModal({ open: false, project: null })}
          title={projectModal.project ? "Edit project" : "Create project"}
        >
          <ProjectForm
            initialValues={projectModal.project}
            onCancel={() => setProjectModal({ open: false, project: null })}
            onSubmit={handleProjectSubmit}
            submitLabel={projectModal.project ? "Update project" : "Create project"}
          />
        </Modal>
      ) : null}
    </section>
  );
}
