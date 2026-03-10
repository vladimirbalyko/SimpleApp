import { useState } from "react";
import { DeletePopup } from "./popups/DeletePopup";

interface IExternalObjectItemProps {
    id: string;
    name: string;
    onDetailsClick: (id: string) => void;
    onDeleteClick: (id: string) => void;
}

export const ExternalObjectItem: React.FC<IExternalObjectItemProps> = (props) => {
    const { id, name, onDetailsClick, onDeleteClick } = props;

    const [isConfirmOpen, setIsConfirmOpen] = useState(false);

    const handleDetailsClick = () => {
        onDetailsClick(id);
    };

    const handelCancelClick = () => {
        setIsConfirmOpen(false);
    }


    const handleDeleteConfirm = () => {
        onDeleteClick(id);
        setIsConfirmOpen(false);
    };

    return (
        <>
            <div className='flex-row'>
                <div><strong>{name}</strong></div>
                <div>
                    <button onClick={handleDetailsClick}>
                        Details
                    </button>
                    <button onClick={() => setIsConfirmOpen(true)}>Delete</button>
                </div>
            </div>
            {isConfirmOpen && (
                <DeletePopup name={name} onCancel={handelCancelClick} onDelete={handleDeleteConfirm} />
            )}
        </>
    );
};