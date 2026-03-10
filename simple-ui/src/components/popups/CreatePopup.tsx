import { useState } from "react";

interface ICreatePopupProps {
    onCancel: () => void;
    onCreate: (name: string, description: string) => void;
}

export const CreatePopup: React.FC<ICreatePopupProps> = (props) => {
    const { onCancel, onCreate } = props;

    const [name, setName] = useState("");
    const [description, setDescription] = useState("");

    const handleCreateClick = () => {
        onCreate(name, description);
        setName("");
        setDescription("");
    };

    const handleCancelClick = () => {
        onCancel();
        setName("");
        setDescription("");
    }

    return (
        <div className="modal-backdrop">
            <div className="modal">
                <h3>Create External Object</h3>
                <div className="modal-content">
                    <div className="form-field">
                        <label htmlFor="name">Name:</label>
                        <input type="text" id="name" value={name} onChange={(e) => setName(e.target.value)} />
                    </div>
                    <div className="form-field">
                        <label htmlFor="data">Description:</label>
                        <textarea id="data" rows={4} value={description} onChange={(e) => setDescription(e.target.value)} />
                    </div>
                </div>
                <div className="modal-actions">
                    <button onClick={handleCancelClick}>
                        Cancel
                    </button>
                    <button
                        className="danger"
                        onClick={handleCreateClick}
                    >
                        Create
                    </button>
                </div>
            </div>
        </div>
    );
};