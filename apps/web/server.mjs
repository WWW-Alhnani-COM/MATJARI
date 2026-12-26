import http from "node:http";
import https from "node:https";
import { createReadStream, promises as fs } from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";

const port = Number(process.env.PORT ?? 10000);
const apiOrigin = process.env.MATJARI_API_ORIGIN;
const distDirectory = path.resolve(path.dirname(fileURLToPath(import.meta.url)), "dist");

if (!apiOrigin) {
  throw new Error("MATJARI_API_ORIGIN must be configured with the public MATJARI API origin.");
}

const upstream = new URL(apiOrigin);
if (upstream.protocol !== "https:" && upstream.protocol !== "http:") {
  throw new Error("MATJARI_API_ORIGIN must use HTTP or HTTPS.");
}

const mimeTypes = {
  ".avif": "image/avif",
  ".css": "text/css; charset=utf-8",
  ".gif": "image/gif",
  ".html": "text/html; charset=utf-8",
  ".ico": "image/x-icon",
  ".jpeg": "image/jpeg",
  ".jpg": "image/jpeg",
  ".js": "text/javascript; charset=utf-8",
  ".json": "application/json; charset=utf-8",
  ".png": "image/png",
  ".svg": "image/svg+xml",
  ".txt": "text/plain; charset=utf-8",
  ".webp": "image/webp",
  ".woff": "font/woff",
  ".woff2": "font/woff2",
};

const hopByHopHeaders = new Set([
  "connection",
  "keep-alive",
  "proxy-authenticate",
  "proxy-authorization",
  "te",
  "trailer",
  "transfer-encoding",
  "upgrade",
]);

function sendText(response, statusCode, message) {
  response.writeHead(statusCode, {
    "Content-Type": "text/plain; charset=utf-8",
    "Cache-Control": "no-store",
    "X-Content-Type-Options": "nosniff",
  });
  response.end(message);
}

function proxyApi(request, response) {
  const transport = upstream.protocol === "https:" ? https : http;
  const headers = { ...request.headers };
  const connectionTokens = String(headers.connection ?? "")
    .split(",")
    .map((value) => value.trim().toLowerCase())
    .filter(Boolean);

  for (const name of hopByHopHeaders) delete headers[name];
  for (const name of connectionTokens) delete headers[name];

  headers.host = upstream.host;
  headers["x-forwarded-host"] = request.headers.host ?? "";
  headers["x-forwarded-proto"] =
    request.headers["x-forwarded-proto"] ??
    (request.socket.encrypted ? "https" : "http");

  const proxyRequest = transport.request(
    new URL(request.url, upstream),
    { method: request.method, headers },
    (upstreamResponse) => {
      const responseHeaders = { ...upstreamResponse.headers };
      const responseConnectionTokens = String(responseHeaders.connection ?? "")
        .split(",")
        .map((value) => value.trim().toLowerCase())
        .filter(Boolean);

      for (const name of hopByHopHeaders) delete responseHeaders[name];
      for (const name of responseConnectionTokens) delete responseHeaders[name];

      // Preserve Set-Cookie as returned by ASP.NET Core so __Host- cookies
      // are stored against the public MATJARI web origin, not the API origin.
      response.writeHead(upstreamResponse.statusCode ?? 502, responseHeaders);
      upstreamResponse.pipe(response);
    },
  );

  proxyRequest.setTimeout(120_000, () => {
    proxyRequest.destroy(new Error("The upstream API request timed out."));
  });
  proxyRequest.on("error", (error) => {
    if (response.headersSent) {
      response.destroy(error);
      return;
    }
    response.writeHead(502, {
      "Content-Type": "application/json; charset=utf-8",
      "Cache-Control": "no-store",
    });
    response.end(JSON.stringify({
      title: "تعذر الاتصال بخدمة MATJARI API.",
      detail: "تحقق من جاهزية خدمة API ثم أعد المحاولة.",
    }));
  });

  request.pipe(proxyRequest);
}

async function serveStatic(request, response) {
  if (request.method !== "GET" && request.method !== "HEAD") {
    sendText(response, 405, "Method Not Allowed");
    return;
  }

  let pathname;
  try {
    pathname = decodeURIComponent(new URL(request.url, "http://localhost").pathname);
  } catch {
    sendText(response, 400, "Bad Request");
    return;
  }

  const relativePath = pathname === "/" ? "index.html" : pathname.replace(/^\/+/, "");
  let filePath = path.resolve(distDirectory, relativePath);
  if (filePath !== distDirectory && !filePath.startsWith(distDirectory + path.sep)) {
    sendText(response, 403, "Forbidden");
    return;
  }

  let fileInfo;
  try {
    fileInfo = await fs.stat(filePath);
    if (!fileInfo.isFile()) throw new Error("Not a file");
  } catch {
    // Client-side routes should resolve to the React application entry point.
    filePath = path.join(distDirectory, "index.html");
    try {
      fileInfo = await fs.stat(filePath);
    } catch {
      sendText(response, 503, "Frontend build output is not available.");
      return;
    }
  }

  const extension = path.extname(filePath).toLowerCase();
  const isHtml = extension === ".html";
  response.writeHead(200, {
    "Content-Type": mimeTypes[extension] ?? "application/octet-stream",
    "Content-Length": fileInfo.size,
    "Cache-Control": isHtml ? "no-cache" : "public, max-age=31536000, immutable",
    "X-Content-Type-Options": "nosniff",
  });

  if (request.method === "HEAD") {
    response.end();
    return;
  }

  createReadStream(filePath).on("error", () => {
    if (!response.headersSent) sendText(response, 500, "Unable to read the requested file.");
    else response.destroy();
  }).pipe(response);
}

const server = http.createServer((request, response) => {
  const pathname = new URL(request.url, "http://localhost").pathname;

  if (pathname === "/healthz") {
    response.writeHead(200, {
      "Content-Type": "application/json; charset=utf-8",
      "Cache-Control": "no-store",
    });
    response.end(JSON.stringify({ status: "ok", service: "matjari-web-proxy" }));
    return;
  }

  if (pathname === "/api" || pathname.startsWith("/api/")) {
    proxyApi(request, response);
    return;
  }

  void serveStatic(request, response);
});

server.listen(port, "0.0.0.0", () => {
  console.log(`MATJARI web and same-origin API proxy listening on port ${port}`);
});
