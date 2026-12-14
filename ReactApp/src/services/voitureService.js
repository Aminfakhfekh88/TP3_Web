const API_URL = "http://localhost:5156/api/Voiture";

export async function getVoitures() {
  const response = await fetch(`${API_URL}/GetVoitures`);
  if (!response.ok) {
    throw new Error("Failed to fetch voitures");
  }
  return response.json();
}

export async function getVoitureById(id) {
  const response = await fetch(`${API_URL}/GetVoituresById/${id}`);
  if (!response.ok) {
    throw new Error("Failed to fetch voiture");
  }
  return response.json();
}

export async function addVoiture(voiture) {
  const response = await fetch(`${API_URL}/AddVoiture`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(voiture),
  });
  if (!response.ok) {
    const message = await response.text();
    throw new Error(message || "Failed to add voiture");
  }
  return response.json();
}

export async function updateVoiture(id, voiture) {
  const response = await fetch(`${API_URL}/UpdateVoiture/${id}`, {
    method: "PUT",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(voiture),
  });
  if (!response.ok) {
    throw new Error("Failed to update voiture");
  }
  return response.json();
}

export async function deleteVoiture(id) {
  const response = await fetch(`${API_URL}/DeleteVoiture/${id}`, {
    method: "DELETE",
  });
  if (!response.ok) {
    throw new Error("Failed to delete voiture");
  }
}
