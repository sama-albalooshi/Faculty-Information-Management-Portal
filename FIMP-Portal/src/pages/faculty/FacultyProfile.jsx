import { useState, useEffect } from "react";
import { Camera, Pencil, X } from "lucide-react";
import FormField from "../../components/ui/FormField";
import facultyProfileService from "../../services/facultyProfileService";
import { useAuth } from "../../context/AuthContext";
import { getFileUrl } from "../../services/api";
import { DEPARTMENTS } from "../../constants/departments";

const EMPTY_PROFILE = {
  fullName: "",
  department: "",
  officeNumber: "",
  email: "",
  position: "",
  highestQualification: "",
  specialization: "",
  researchInterests: "",
  linkedIn: "",
  biography: "",
  officeHours: "",
  photoUrl: "",
};

export default function FacultyProfile() {
  const [profile, setProfile] = useState(EMPTY_PROFILE);
  const [draft, setDraft] = useState(EMPTY_PROFILE);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [isEditing, setIsEditing] = useState(false);
  const [showToast, setShowToast] = useState(false);
  const { updateUser } = useAuth();

  useEffect(() => {
    facultyProfileService
      .getMyProfile()
      .then((res) => {
        setProfile(res.data);
        setDraft(res.data);
      })
      .catch(() => {})
      .finally(() => setLoading(false));
  }, []);

  const handleChange = (field) => (e) =>
    setDraft((p) => ({ ...p, [field]: e.target.value }));

  const startEditing = () => {
    setDraft(profile);
    setIsEditing(true);
  };

  const cancelEditing = () => {
    setDraft(profile);
    setIsEditing(false);
  };

  const handleSave = async (e) => {
    e.preventDefault();
    setSaving(true);
    try {
      await facultyProfileService.updateMyProfile(draft);
      setProfile(draft);
      updateUser({ fullName: draft.fullName });
      setIsEditing(false);
      setShowToast(true);
      setTimeout(() => setShowToast(false), 2500);
    } catch (err) {
      alert("An error occurred while saving");
    } finally {
      setSaving(false);
    }
  };

  const handlePhotoChange = async (e) => {
    const file = e.target.files[0];
    if (!file) return;
    const formData = new FormData();
    formData.append("photo", file);
    const res = await facultyProfileService.uploadPhoto(formData);
    setProfile((p) => ({ ...p, photoUrl: res.data.photoUrl }));
    setDraft((p) => ({ ...p, photoUrl: res.data.photoUrl }));
  };

  if (loading) return <div>Loading profile...</div>;

  return (
    <div className="card">
      <div className="card-header">
        <h2>My Profile</h2>
        {!isEditing ? (
          <button className="btn-primary" onClick={startEditing}>
            <Pencil size={16} style={{ verticalAlign: "middle", marginRight: 6 }} /> Edit
          </button>
        ) : (
          <div style={{ display: "flex", gap: 8 }}>
            <button className="btn-secondary" onClick={cancelEditing} disabled={saving}>
              <X size={16} style={{ verticalAlign: "middle", marginRight: 6 }} /> Cancel
            </button>
            <button className="btn-primary" onClick={handleSave} disabled={saving}>
              {saving ? "Saving..." : "Save Changes"}
            </button>
          </div>
        )}
      </div>

      <div className="avatar-upload">
        <img
          src={profile.photoUrl ? getFileUrl(profile.photoUrl) : "https://via.placeholder.com/72"}
          alt="Profile"
          className="avatar-preview"
        />
        {isEditing && (
          <label className="btn-secondary" style={{ display: "inline-flex", alignItems: "center", gap: 6 }}>
            <Camera size={16} /> Change Photo
            <input type="file" accept="image/*" hidden onChange={handlePhotoChange} />
          </label>
        )}
      </div>

      {!isEditing ? (
        <ProfileView profile={profile} />
      ) : (
        <form onSubmit={handleSave}>
          <div className="form-grid">
            <FormField label="Full Name">
              <input value={draft.fullName} onChange={handleChange("fullName")} required />
            </FormField>
            <FormField label="Department">
              <select value={draft.department} onChange={handleChange("department")} required>
                <option value="">Select department</option>
                {DEPARTMENTS.map((d) => <option key={d} value={d}>{d}</option>)}
              </select>
            </FormField>
            <FormField label="Office Number">
              <input value={draft.officeNumber} onChange={handleChange("officeNumber")} />
            </FormField>
            <FormField label="Email">
              <input type="email" value={draft.email} onChange={handleChange("email")} required />
            </FormField>
            <FormField label="Position">
              <input value={draft.position} onChange={handleChange("position")} placeholder="Assistant Professor" />
            </FormField>
            <FormField label="Highest Qualification">
              <input value={draft.highestQualification} onChange={handleChange("highestQualification")} placeholder="PhD" />
            </FormField>
            <FormField label="Area of Specialization">
              <input value={draft.specialization} onChange={handleChange("specialization")} />
            </FormField>
            <FormField label="LinkedIn">
              <input value={draft.linkedIn} onChange={handleChange("linkedIn")} placeholder="linkedin.com/in/..." />
            </FormField>
            <FormField label="Office Hours">
              <input value={draft.officeHours} onChange={handleChange("officeHours")} placeholder="Sun/Tue 10-12" />
            </FormField>

            <div className="full-width">
              <FormField label="Research Interests">
                <textarea rows={3} value={draft.researchInterests} onChange={handleChange("researchInterests")} />
              </FormField>
            </div>
            <div className="full-width">
              <FormField label="Biography">
                <textarea rows={4} value={draft.biography} onChange={handleChange("biography")} />
              </FormField>
            </div>
          </div>
        </form>
      )}

      {showToast && <div className="save-toast">Profile updated successfully</div>}
    </div>
  );
}

function ProfileView({ profile }) {
  return (
    <div className="profile-view">
      <div className="profile-view-section">
        <h3 className="profile-view-title">Basic Information</h3>
        <div className="profile-view-grid">
          <ProfileField label="Full Name" value={profile.fullName} />
          <ProfileField label="Department" value={profile.department} />
          <ProfileField label="Position" value={profile.position} />
          <ProfileField label="Email" value={profile.email} />
          <ProfileField label="Office Number" value={profile.officeNumber} />
          <ProfileField label="Office Hours" value={profile.officeHours} />
        </div>
      </div>

      <div className="profile-view-section">
        <h3 className="profile-view-title">Academic Background</h3>
        <div className="profile-view-grid">
          <ProfileField label="Highest Qualification" value={profile.highestQualification} />
          <ProfileField label="Area of Specialization" value={profile.specialization} />
          <ProfileField label="LinkedIn" value={profile.linkedIn} isLink />
        </div>
      </div>

      <div className="profile-view-section">
        <h3 className="profile-view-title">Research Interests</h3>
        <p className="profile-view-text">{profile.researchInterests || "—"}</p>
      </div>

      <div className="profile-view-section">
        <h3 className="profile-view-title">Biography</h3>
        <p className="profile-view-text">{profile.biography || "—"}</p>
      </div>
    </div>
  );
}

function ProfileField({ label, value, isLink }) {
  return (
    <div className="profile-view-field">
      <span className="profile-view-label">{label}</span>
      {isLink && value ? (
        <a href={value.startsWith("http") ? value : `https://${value}`} target="_blank" rel="noreferrer" className="profile-view-value">
          {value}
        </a>
      ) : (
        <span className="profile-view-value">{value || "—"}</span>
      )}
    </div>
  );
}