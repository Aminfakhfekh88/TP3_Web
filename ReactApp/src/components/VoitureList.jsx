function VoitureList({ voitures, onEdit, onDelete }) {
  if (voitures.length === 0) {
    return <p>No voitures found.</p>;
  }

  return (
    <table border="1" cellPadding="8" cellSpacing="0" style={{ width: "100%", borderCollapse: "collapse" }}>
      <thead>
        <tr>
          <th>ID</th>
          <th>Name</th>
          <th>Model</th>
          <th>Actions</th>
        </tr>
      </thead>
      <tbody>
        {voitures.map((v) => (
          <tr key={v.id}>
            <td>{v.id}</td>
            <td>{v.name}</td>
            <td>{v.model}</td>
            <td style={{ display: "flex", gap: "0.5rem" }}>
              <button onClick={() => onEdit(v)}>Edit</button>
              <button onClick={() => onDelete(v.id)}>Delete</button>
            </td>
          </tr>
        ))}
      </tbody>
    </table>
  );
}

export default VoitureList;
