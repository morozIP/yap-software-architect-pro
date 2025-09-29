import pool from "./db.js";

export async function getDevices() {
    const { rows } = await pool.query("SELECT id, name, type, location, status FROM sensors");
    return rows;
}

export async function getDeviceById(id) {
    const { rows } = await pool.query(
        "SELECT id, name, type, location, status FROM sensors WHERE id = $1",
        [id]
    );
    return rows[0] || null;
}

export async function insertDevice({ name, type, location, status = 'active' }) {
    const { rows } = await pool.query(
        "INSERT INTO sensors (name, type, location, status) VALUES ($1, $2, $3, $4) RETURNING id",
        [name, type, location, status]
    );
    return rows[0].id;
}
