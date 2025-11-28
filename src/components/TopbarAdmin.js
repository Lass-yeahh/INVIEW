import React from "react";
import { FaBars } from "react-icons/fa";
import "../components/Topbar.css";

export default function TopbarAdmin({ toggleSidebar }) {
    return (
        <header className="topbar">
            <button className="menu-btn" onClick={toggleSidebar} aria-label="Toggle sidebar">
                <FaBars />
            </button>
            <h1 className="topbar-title">Admin Panel</h1>
            <div className="topbar-right">Welcome, Admin</div>
        </header>
    );
}
