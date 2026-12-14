import { useEffect, useState } from "react";
import VoitureForm from "./components/VoitureForm";
import VoitureList from "./components/VoitureList";
import {
  getVoitures,
  addVoiture,
  updateVoiture,
  deleteVoiture,
} from "./services/voitureService";

function App() {
  const [voitures, setVoitures] = useState([]);
  const [editingVoiture, setEditingVoiture] = useState(null);
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(true);

  const loadVoitures = async () => {
    try {
      setError("");
      setLoading(true);
      const data = await getVoitures();
      setVoitures(data);
    } catch (err) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadVoitures();
  }, []);

  const handleFormSubmit = async (voitureData) => {
    try {
      setError("");
      if (editingVoiture) {
        await updateVoiture(editingVoiture.id, voitureData);
        setEditingVoiture(null);
      } else {
        await addVoiture(voitureData);
      }
      await loadVoitures();
    } catch (err) {
      setError(err.message);
    }
  };

  const handleDelete = async (id) => {
    try {
      setError("");
      await deleteVoiture(id);
      if (editingVoiture?.id === id) {
        setEditingVoiture(null);
      }
      await loadVoitures();
    } catch (err) {
      setError(err.message);
    }
  };

  return (
    <div style={{ maxWidth: "700px", margin: "2rem auto", padding: "0 1rem", fontFamily: "sans-serif" }}>
      <h1>Voitures CRUD</h1>
      {error && <p style={{ color: "red" }}>{error}</p>}
      <VoitureForm
        onSubmit={handleFormSubmit}
        editingVoiture={editingVoiture}
        onCancelEdit={() => setEditingVoiture(null)}
      />
      {loading ? (
        <p>Loading...</p>
      ) : (
        <VoitureList
          voitures={voitures}
          onEdit={setEditingVoiture}
          onDelete={handleDelete}
        />
      )}
    </div>
  );
}

export default App;
