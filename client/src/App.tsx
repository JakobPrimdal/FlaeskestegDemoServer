import "./index.css";
import {useState} from "react";

const BASE_URL = "http://localhost:5001"

export function App() {
    const [flaeskestegs, setFlaeskestegs] = useState([])
    const [sproedhed, setSproedhed] = useState()
    const [smagerGodt, setSmagerGodt] = useState()

    const getFlaeskestegs = async () => {
        const res = await fetch(`${BASE_URL}/GetFlaeskesteg`)
        const data = await res.json()
        setFlaeskestegs(data)
    }

    const createFlaeskesteg = async () => {
        await fetch(`${BASE_URL}/CreateFlaeskesteg?spreodhed=${sproedhed}`, {
            method: "POST",
        })
        getFlaeskestegs()
    }

    const updateFlaeskesteg = async () => {
        await fetch(
            `${BASE_URL}/UpdateFlaeskesteg?sproedhed=${sproedhed}&smagerGodt=${smagerGodt}`,
            {method: "PATCH"}
        );
        getFlaeskestegs();
    };

    const deleteFlaeskesteg = async () => {
        await fetch(`${BASE_URL}/DeleteFlaeskesteg?spreodhed=${sproedhed}`, {
            method: "DELETE",
        })
        getFlaeskestegs()
    }

    return (
        <div className="app">
            <input
                type="number"
                value={sproedhed}
                onChange={(e) => setSproedhed(e.target.value)}
            />

            <label>
                SmagerGodt:
                <input
                    type="checkbox"
                    checked={smagerGodt}
                    onChange={(e) => setSmagerGodt(e.target.checked)}
                />
            </label>

            <button onClick={getFlaeskestegs}>Get</button>
            <button onClick={createFlaeskesteg}>Create</button>
            <button onClick={updateFlaeskesteg}>Update</button>
            <button onClick={deleteFlaeskesteg}>Delete</button>

            <ul>
                {flaeskestegs.length === 0 ? (
                    <p>No flaeskestegs at the moment</p>
                ) : (
                    flaeskestegs.map((f, i) => (
                        <li key={i}>
                            Sproedhed: {f.sproedhed}, SmagerGodt: {String(f.smagerGodt)}
                        </li>
                    ))
                )}
            </ul>
        </div>
    );
}

export default App;
