import express from "express";
import dotenv from "dotenv";
import router from "./routes/telemetryRoutes.js";

dotenv.config();
const app = express();
app.use(express.json());

app.use("/telemetry", router);

const port = process.env.PORT || 3000;
app.listen(port, () => console.log(`🚀 TelemetryService running on port ${port}`));