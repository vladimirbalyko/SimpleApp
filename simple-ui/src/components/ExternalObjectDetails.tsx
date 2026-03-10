import { useParams } from "react-router-dom";
import { useAppContext } from "../context/AppContext";

export const ExternalObjectDetails: React.FC = () => {
    const { externalObjects } = useAppContext();
    const { id } = useParams<{ id: string }>();

    const object = externalObjects.find(obj => obj.id === id);

    return (
        <div>
            <p>External Object Details</p>
            {object?.data && (
                <div>
                    <h2>{object.name}</h2>
                    <ul>
                        {Object.entries(object.data).map(([key, value]) => (
                            <div key={key}>
                                <strong>{key}:</strong> {value as string}
                            </div>
                        ))}

                    </ul>
                </div>
            )}
            {!object?.data && <p>Object not found</p>}
        </div>
    );
};