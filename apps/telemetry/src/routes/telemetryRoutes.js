import express from "express";
import { getDeviceById } from "../repository.js";

const router = express.Router();

// Маршрут для получения конкретного сенсора (аналогично .NET API)
router.get("/sensors/:id", async (req, res) => {
    try {
        const id = parseInt(req.params.id);
        if (isNaN(id)) {
            return res.status(400).json({ message: "Invalid sensor ID" });
        }

        const sensor = await getDeviceById(id);

        if (!sensor) {
            return res.status(404).json({ message: `Sensor with id ${id} not found` });
        }

        res.json(sensor);
    } catch (error) {
        console.error("Error fetching sensor:", error);
        res.status(500).json({ message: "Internal server error" });
    }
});

export default router;