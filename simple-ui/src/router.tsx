import { createBrowserRouter } from "react-router-dom";
import App from "./App";
import { ExternalObjectsComponent } from "./components/ExternalObjectsComponent";
import { ExternalObjectDetails } from "./components/ExternalObjectDetails";


export const router = createBrowserRouter([
    {
        path: "/",
        element: <App />,
    },
    {
        path: "/external-objects",
        element: <ExternalObjectsComponent />,
        children: [
            {
                path: ":id",
                element: <ExternalObjectDetails />,
            },
        ],
    },
    {
        path: "*",
        element: <App />,
    }
]);