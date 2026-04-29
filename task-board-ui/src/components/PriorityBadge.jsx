import { formatEnumLabel } from "../services/taskMetadata";

export default function PriorityBadge({ priority }) {
  return (
    <span className={`priority-badge priority-badge--${priority?.toLowerCase()}`}>
      {formatEnumLabel(priority)}
    </span>
  );
}
