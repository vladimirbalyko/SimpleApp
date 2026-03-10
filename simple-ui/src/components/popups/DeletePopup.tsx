interface IDeletePopupProps {
    name: string;
    onCancel: () => void;
    onDelete: () => void;
}

export const DeletePopup: React.FC<IDeletePopupProps> = (props) => {
    const { name, onCancel, onDelete } = props;

    return (
        <div className="modal-backdrop">
            <div className="modal">
                <h3>Delete item?</h3>
                <p>
                    Are you sure you want to delete <strong>{name}</strong>?
                    <br />
                    This action cannot be undone.
                </p>
                <div className="modal-actions">
                    <button onClick={onCancel}>
                        Cancel
                    </button>
                    <button
                        className="danger"
                        onClick={onDelete}
                    >
                        Delete
                    </button>
                </div>
            </div>
        </div>
    );
};