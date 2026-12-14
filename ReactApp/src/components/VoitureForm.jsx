import { useEffect, useState } from "react";

function VoitureForm({ onSubmit, editingVoiture, onCancelEdit }) {
  const [name, setName] = useState("");
  const [model, setModel] = useState("");

  useEffect(() => {
    if (editingVoiture) {
      setName(editingVoiture.name || "");
      setModel(editingVoiture.model || "");
    } else {
      setName("");
      setModel("");
    }
  }, [editingVoiture]);

  const handleSubmit = (e) => {
    e.preventDefault();
    if (!name.trim() || !model.trim()) return;
    onSubmit({ name: name.trim(), model: model.trim() });
    if (!editingVoiture) {
      setName("");
      setModel("");
    }
  };

  return (
    <form onSubmit={handleSubmit} style={{ marginBottom: "1.5rem", display: "flex", gap: "0.5rem", flexWrap: "wrap" }}>
      <input
        type="text"
        placeholder="Name (e.g. Toyota)"
        value={name}
        onChange={(e) => setName(e.target.value)}
        required
      />
      <input
        type="text"
        placeholder="Model (e.g. Corolla)"
        value={model}
        onChange={(e) => setModel(e.target.value)}
        required
      />
      <button type="submit">
        {editingVoiture ? "Update Voiture" : "Add Voiture"}
      </button>
      {editingVoiture && (
        <button type="button" onClick={onCancelEdit}>
          Cancel
        </button>
      )}
    </form>
  );
}

export default VoitureForm;
