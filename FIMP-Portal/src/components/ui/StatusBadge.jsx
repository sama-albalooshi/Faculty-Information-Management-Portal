const STATUS_STYLES = {
  Published: "badge-green",
  Accepted: "badge-gold",
  "Under Review": "badge-gray",
  Draft: "badge-gray",
  Submitted: "badge-green",
  Approved: "badge-green",
  Rejected: "badge-red",
};

export default function StatusBadge({ status }) {
  return <span className={`badge ${STATUS_STYLES[status] || "badge-gray"}`}>{status}</span>;
}