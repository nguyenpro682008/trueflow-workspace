// Local bridge: indicator (Quantower / ATAS / MotiveWave / Sierra Chart)
// pushes Level 2 + trades here; the web UI subscribes via Server-Sent Events.
//
//   node bridge/server.mjs            # listens on http://localhost:8787
//
// Indicator -> bridge (one JSON object per POST, or NDJSON lines):
//   POST /ingest  {"type":"trade","symbol":"NQ","price":21486.25,"qty":3,"side":"buy","ts":1730000000000}
//   POST /ingest  {"type":"depth","symbol":"NQ","bids":[[21486.0,12],[21485.75,7]],"asks":[[21486.25,9]]}
//   side: "buy" = aggressor bought at ask, "sell" = aggressor sold at bid.
//
// UI -> bridge:
//   GET /events   (SSE stream consumed by index.html "Bridge localhost" mode)
//   GET /health
import { createServer } from "node:http";

const PORT = process.env.PORT || 8787;
const clients = new Set();

function broadcast(obj) {
  const line = `data: ${JSON.stringify(obj)}\n\n`;
  for (const res of clients) res.write(line);
}

const server = createServer((req, res) => {
  res.setHeader("Access-Control-Allow-Origin", "*");
  res.setHeader("Access-Control-Allow-Headers", "content-type");
  if (req.method === "OPTIONS") return res.writeHead(204).end();

  if (req.url === "/health") {
    res.writeHead(200, { "content-type": "application/json" });
    return res.end(JSON.stringify({ ok: true, clients: clients.size }));
  }
  if (req.url === "/events") {
    res.writeHead(200, {
      "content-type": "text/event-stream",
      "cache-control": "no-cache",
      connection: "keep-alive",
    });
    res.write(": connected\n\n");
    clients.add(res);
    const ping = setInterval(() => res.write(": ping\n\n"), 20000);
    req.on("close", () => { clearInterval(ping); clients.delete(res); });
    return;
  }
  if (req.url === "/ingest" && req.method === "POST") {
    let body = "";
    req.on("data", c => { body += c; if (body.length > 5_000_000) req.destroy(); });
    req.on("end", () => {
      let accepted = 0;
      for (const line of body.split("\n")) {
        if (!line.trim()) continue;
        try { broadcast(JSON.parse(line)); accepted++; } catch { /* skip bad line */ }
      }
      res.writeHead(200, { "content-type": "application/json" });
      res.end(JSON.stringify({ accepted }));
    });
    return;
  }
  res.writeHead(404).end("not found");
});

server.listen(PORT, "127.0.0.1", () =>
  console.log(`orderflow bridge on http://localhost:${PORT}  (POST /ingest, GET /events)`));
