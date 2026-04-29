import { apiRequest } from "./apiClient";

function buildQueryString(query = {}) {
  const searchParams = new URLSearchParams();

  Object.entries(query).forEach(([key, value]) => {
    if (value !== "" && value !== null && value !== undefined) {
      searchParams.set(key, value);
    }
  });

  const queryString = searchParams.toString();
  return queryString ? `?${queryString}` : "";
}

export const taskBoardApi = {
  getDashboard() {
    return apiRequest("/dashboard");
  },

  getProjects() {
    return apiRequest("/projects");
  },

  getProject(projectId) {
    return apiRequest(`/projects/${projectId}`);
  },

  createProject(payload) {
    return apiRequest("/projects", {
      method: "POST",
      body: payload,
    });
  },

  updateProject(projectId, payload) {
    return apiRequest(`/projects/${projectId}`, {
      method: "PUT",
      body: payload,
    });
  },

  deleteProject(projectId) {
    return apiRequest(`/projects/${projectId}`, {
      method: "DELETE",
    });
  },

  getProjectTasks(projectId, query) {
    return apiRequest(`/projects/${projectId}/tasks${buildQueryString(query)}`);
  },

  createTask(projectId, payload) {
    return apiRequest(`/projects/${projectId}/tasks`, {
      method: "POST",
      body: payload,
    });
  },

  getTask(taskId) {
    return apiRequest(`/tasks/${taskId}`);
  },

  updateTask(taskId, payload) {
    return apiRequest(`/tasks/${taskId}`, {
      method: "PUT",
      body: payload,
    });
  },

  deleteTask(taskId) {
    return apiRequest(`/tasks/${taskId}`, {
      method: "DELETE",
    });
  },

  getComments(taskId) {
    return apiRequest(`/tasks/${taskId}/comments`);
  },

  createComment(taskId, payload) {
    return apiRequest(`/tasks/${taskId}/comments`, {
      method: "POST",
      body: payload,
    });
  },

  deleteComment(commentId) {
    return apiRequest(`/comments/${commentId}`, {
      method: "DELETE",
    });
  },
};
