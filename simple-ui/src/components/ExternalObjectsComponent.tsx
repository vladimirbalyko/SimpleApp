import type React from "react"
import { externalApiService } from "../services/apiService.axios";
import { useAppContext } from "../context/AppContext";
import { Outlet, useNavigate } from "react-router-dom";
import { useEffect, useState } from "react";
import { ExternalObjectItem } from "./ExternalObjectItem";
import { CreatePopup } from "./popups/CreatePopup";

export const ExternalObjectsComponent: React.FC = () => {
    const { externalObjects, setExternalObjects } = useAppContext();
    const navigate = useNavigate();

    const [showList, setShowList] = useState(true);
    const [isCreateOpen, setIsCreateOpen] = useState(false);

    useEffect(() => {
        const fetchExternalObjects = async () => {
            try {
                const data = await externalApiService.getExternalObjectsFromDb();
                setExternalObjects(data);
            } catch (error) {
                console.error('Error fetching external objects:', error);
            }
        };
        fetchExternalObjects();
    }, [setExternalObjects]);

    const handleClick = async () => {
        try {
            const data = await externalApiService.getExternalObjects()
            setExternalObjects(data);
            console.log('Success:', data)
        } catch (error) {
            console.error('Error:', error)
        }
    }

    const handlePostClick = async () => {
        try {
            const data = await externalApiService.createExternalObject({
                name: "Apple MacBook Pro 16",
                data: {
                    "year": 2019,
                    "price": 1849.99,
                    "CPU model": "Intel Core i9",
                    "Hard disk size": "1 TB"
                }
            })
            console.log('Success:', data)
        } catch (error) {
            console.error('Error:', error)
        }
    }

    const handlePutClick = async () => {
        try {
            const data = await externalApiService.updateExternalObject(1, {
                name: "Apple MacBook Pro 16",
                data: {
                    "year": 2019,
                    "price": 1849.99,
                    "CPU model": "Intel Core i9",
                    "Hard disk size": "1 TB"
                }
            })
            console.log('Success:', data);
        } catch (error) {
            console.error('Error:', error);
        }
    }

    const handleDetailsClick = (id: string) => {
        setShowList(false);
        navigate(`/external-objects/${id}`);
    }

    const handleDeleteClick = async (id: string) => {
        try {
            await externalApiService.deleteExternalObjectFromDb(id);
            const updatedObjects = externalObjects.filter(obj => obj.id !== id);
            setExternalObjects(updatedObjects);
        } catch (error) {
            console.error('Error deleting object:', error);
        }
    }

    const handleBackClick = () => {
        setShowList(true);
        navigate(`/external-objects`);
    }

    const handleGetFromDbClick = async () => {
        try {
            const data = await externalApiService.getExternalObjectsFromDb();
            setExternalObjects(data);
            console.log('Success:', data);
        } catch (error) {
            console.error('Error:', error);
        }
    }

    const handleSyncClick = async () => {
        try {
            const data = await externalApiService.syncExternalObjects();
            setExternalObjects(data);
            console.log('Success:', data);
        } catch (error) {
            console.error('Error:', error);
        }
    }

    const handleCreateClick = async (name: string, description: string) => {
        try {
            const data = await externalApiService.createExternalObjectInDbAsync({
                name,
                data: {
                    description
                }
            });
            setExternalObjects([...externalObjects, data]);
            setIsCreateOpen(false);
        } catch (error) {
            console.error('Error creating object:', error);
        }
    }

    return (
        <>
            <div className="container">
                <div className="flex-row">
                    <button onClick={handleClick}>Click GET</button>
                    <button onClick={handlePostClick}>Click POST</button>
                    <button onClick={handlePutClick}>Click PUT</button>
                    {/* <button onClick={null}>Click DELETE</button>
                        <button onClick={null}>Click PATCH</button> */}
                </div>
                {showList && (
                    <div>
                        <div>
                            <h2>External Objects</h2>
                            <div className='header'>
                                {externalObjects.map((obj, index) => (
                                    <ExternalObjectItem id={obj.id!} name={obj.name} onDetailsClick={handleDetailsClick} onDeleteClick={handleDeleteClick} key={index} />
                                ))}
                            </div>
                        </div>
                    </div>
                )}
                <div>
                    <Outlet />
                </div>
                <div className="action-panel">
                    <div className="flex">
                        <button onClick={handleGetFromDbClick}>Get from DB</button>
                        <button onClick={handleSyncClick}>Sync</button>
                    </div>

                    <button onClick={() => setIsCreateOpen(true)}>Create</button>
                    {!showList && <button onClick={handleBackClick}>Back to List</button>}
                </div>
            </div>
            {isCreateOpen && (
                <CreatePopup onCreate={handleCreateClick} onCancel={() => setIsCreateOpen(false)} />
            )}
        </>
    )
} 