import { createContext, useContext, useState } from "react";
import type { ExternalObject } from "../services/models/ExternalObject";


export interface IAppState {
    externalObjects: ExternalObject[];
    setExternalObjects: (externalObjects: ExternalObject[]) => void;
}

const AppContext = createContext<IAppState>({
    externalObjects: [],
    setExternalObjects: () => { },
});

export const AppProvider: React.FC<{ children: React.ReactNode }> = ({ children }) => {
    const [externalObjects, setExternalObjects] = useState<ExternalObject[]>([]);

    const value: IAppState = {
        externalObjects,
        setExternalObjects,
    };

    return (
        <AppContext.Provider value={value}>
            {children}
        </AppContext.Provider>
    );
};

// eslint-disable-next-line react-refresh/only-export-components
export const useAppContext = (): IAppState => {
    const context = useContext(AppContext);

    if (!context) {
        throw new Error("useAppContext must be used within a AppProvider");
    }

    return context;
};