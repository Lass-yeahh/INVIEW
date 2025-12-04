// import React from "react";
// import { FaBars } from "react-icons/fa";
// import "../styles/Topbar.css";

// export default function TopbarAdmin({ toggleSidebar }) {
//     return (
//         <header className="topbar">
//             <button className="menu-btn" onClick={toggleSidebar} aria-label="Toggle sidebar">
//                 <FaBars />
//             </button>
//             <h1 className="topbar-title">Admin Panel</h1>
//             <div className="topbar-right">Welcome, Admin</div>
//         </header>
//     );
// }

import React from "react";
import { FaBars } from "react-icons/fa";
import "../styles/Topbar.css";

export default function TopbarAdmin({ toggleSidebar }) {
    return (
        <header className="topbar">
            <button
                className="menu-btn"
                onClick={toggleSidebar}
                aria-label="Toggle sidebar"
            >
                <FaBars />
            </button>

            {/* Center logo */}
            <div className="topbar-logo-wrapper">
                <img
                    src="/WinWireLogo 1.png"
                    alt="WinWire"
                    className="topbar-logo"
                />
            </div>

            <div className="topbar-right">Welcome, Admin</div>
        </header>
    );
}
