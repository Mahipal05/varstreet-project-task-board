import { formatEnumLabel } from "../services/taskMetadata";

export default function StatusPill({ status }) {
  return (
    <span className={`status-pill status-pill--${status?.toLowerCase()}`}>
      {formatEnumLabel(status)}
    </span>
  );
}
