import React from "react";
import { FaBars } from "react-icons/fa";
import "../components/Topbar.css";

export default function TopbarStaff({ toggleSidebar }) {
    return (
        <header className="topbar">
            <button className="menu-btn" onClick={toggleSidebar}>
                <FaBars />
            </button>
            <h1 className="topbar-title">Staff Panel</h1>

            <div className="topbar-right">
                Welcome Staff
            </div>
        </header>
    );
}
