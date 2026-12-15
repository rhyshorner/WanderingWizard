export const maxBodyBytes = 16 * 1024;
type BackendConfig = { url: string; serviceRoleKey: string };
const reasons = [
  "Dangerous",
  "Hateful",
  "SexualOrChildSafety",
  "Misleading",
  "Copyright",
  "Other",
];
const fields = new Map(
  [
    "id",
    "response",
    "reason",
    "comments",
    "appVersion",
    "modelVersion",
    "isValid",
  ].map((k) => [k.toLowerCase(), k]),
);
const hasNonWhitespace =
  // Exact .NET whitespace compatibility intentionally includes control characters.
  // deno-lint-ignore no-control-regex
  /[^\u0009-\u000d\u0020\u0085\u00a0\u1680\u2000-\u200a\u2028\u2029\u202f\u205f\u3000]/u;

export interface Report {
  id: string;
  response: string;
  reason: string;
  comments: string | null;
  appVersion: string;
  modelVersion: string;
}

export function validateReport(input: unknown): Report | null {
  if (!input || typeof input !== "object" || Array.isArray(input)) return null;
  const value: Record<string, unknown> = {};
  for (const [key, item] of Object.entries(input)) {
    const name = fields.get(key.toLowerCase());
    if (!name || Object.hasOwn(value, name)) return null;
    value[name] = item;
  }
  // Existing JsonContent.Create(ContentReport) includes this computed getter. Never trust or store it.
  if (Object.hasOwn(value, "isValid") && typeof value.isValid !== "boolean") {
    return null;
  }
  if (
    typeof value.id !== "string" ||
    !/^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$/i.test(
      value.id,
    ) ||
    value.id === "00000000-0000-0000-0000-000000000000"
  ) return null;
  if (
    typeof value.response !== "string" ||
    !hasNonWhitespace.test(value.response) || value.response.length > 2400
  ) return null;
  if (
    value.comments != null &&
    (typeof value.comments !== "string" || value.comments.length > 500)
  ) return null;
  // PostgreSQL text cannot represent NUL or malformed Unicode; reject instead of claiming storage failed.
  for (const text of [value.response, value.comments]) {
    if (
      typeof text === "string" && (text.includes("\0") || !text.isWellFormed())
    ) return null;
  }
  const reason = typeof value.reason === "number" && Number.isInteger(value.reason)
    ? reasons[value.reason]
    : typeof value.reason === "string"
    ? reasons.find((r) => r.toLowerCase() === (value.reason as string).toLowerCase())
    : undefined;
  if (
    !reason || value.appVersion !== "0.2.0" ||
    value.modelVersion !== "Qwen2.5-1.5B-Instruct Q4_K_M"
  ) return null;
  return {
    id: value.id.toLowerCase(),
    response: value.response,
    reason,
    comments: value.comments as string | null ?? null,
    appVersion: value.appVersion,
    modelVersion: value.modelVersion,
  };
}

class BodyError extends Error {
  constructor(public status: number) {
    super();
  }
}

async function readBody(request: Request): Promise<unknown> {
  const declared = request.headers.get("content-length");
  if (
    declared !== null &&
    (!/^\d+$/.test(declared) || Number(declared) > maxBodyBytes)
  ) throw new BodyError(413);
  if (!request.body) throw new BodyError(400);
  const reader = request.body.getReader();
  let timer: ReturnType<typeof setTimeout> | undefined;
  try {
    const read = async () => {
      const chunks: Uint8Array[] = [];
      let length = 0;
      while (true) {
        const { value, done } = await reader.read();
        if (done) break;
        length += value.length;
        if (length > maxBodyBytes) throw new BodyError(413);
        chunks.push(value);
      }
      const bytes = new Uint8Array(length);
      let offset = 0;
      for (const chunk of chunks) {
        bytes.set(chunk, offset);
        offset += chunk.length;
      }
      try {
        return JSON.parse(
          new TextDecoder("utf-8", { fatal: true }).decode(bytes),
        );
      } catch {
        throw new BodyError(400);
      }
    };
    return await Promise.race([
      read(),
      new Promise<never>((_, reject) => {
        timer = setTimeout(() => reject(new BodyError(408)), 5000);
      }),
    ]);
  } finally {
    clearTimeout(timer);
    void reader.cancel().catch(() => {});
  }
}

function reply(status: number, body: object = {}): Response {
  return Response.json(body, {
    status,
    headers: {
      "cache-control": "no-store",
      ...(status === 429 ? { "retry-after": "60" } : {}),
    },
  });
}

async function health(config: BackendConfig, transport: typeof fetch): Promise<Response> {
  if (config.url && config.serviceRoleKey) {
    try {
      const response = await transport(
        `${config.url.replace(/\/$/, "")}/rest/v1/rpc/ww_reporting_health`,
        {
          method: "GET",
          cache: "no-store",
          redirect: "error",
          signal: AbortSignal.timeout(3000),
          headers: {
            apikey: config.serviceRoleKey,
            authorization: `Bearer ${config.serviceRoleKey}`,
          },
        },
      );
      if (response.status === 200 && response.body) {
        const reader = response.body.getReader();
        let body = "";
        let size = 0;
        try {
          while (true) {
            const { value, done } = await reader.read();
            if (done) break;
            size += value.length;
            if (size > 16) throw new Error();
            body += new TextDecoder().decode(value);
          }
        } finally {
          await reader.cancel().catch(() => {});
        }
        if (JSON.parse(body) === true) return reply(200, { ok: true });
      } else {
        await response.body?.cancel();
      }
    } catch {
      /* Health output never includes credentials, report data or upstream errors. */
    }
  }
  return reply(503, { ok: false });
}

export function createHandler(
  config: BackendConfig,
  transport: typeof fetch = fetch,
) {
  return async (request: Request): Promise<Response> => {
    if (
      ["/submit-report/health", "/functions/v1/submit-report/health"].includes(new URL(request.url).pathname)
    ) {
      if (request.method !== "GET") {
        return new Response(null, {
          status: 405,
          headers: { allow: "GET", "cache-control": "no-store" },
        });
      }
      return await health(config, transport);
    }
    if (request.method !== "POST") {
      return new Response(null, {
        status: 405,
        headers: { allow: "POST", "cache-control": "no-store" },
      });
    }
    if (
      !/^application\/(?:[a-z0-9.+-]+\+)?json(?:\s*;|$)/i.test(
        request.headers.get("content-type") ?? "",
      )
    ) return reply(415);
    let report: Report | null;
    try {
      report = validateReport(await readBody(request));
    } catch (error) {
      return reply(error instanceof BodyError ? error.status : 400);
    }
    if (!report) return reply(400);
    if (!config.url || !config.serviceRoleKey) return reply(503);
    try {
      const response = await transport(
        `${config.url.replace(/\/$/, "")}/rest/v1/rpc/ww_submit_report`,
        {
          method: "POST",
          redirect: "error",
          signal: AbortSignal.timeout(8000),
          headers: {
            "content-type": "application/json",
            apikey: config.serviceRoleKey,
            authorization: `Bearer ${config.serviceRoleKey}`,
          },
          body: JSON.stringify({ p_report: report }),
        },
      );
      if (!response.ok || !response.body) {
        await response.body?.cancel();
        return reply(503);
      }
      const reader = response.body.getReader();
      const chunks: Uint8Array[] = [];
      let length = 0;
      try {
        while (true) {
          const { value, done } = await reader.read();
          if (done) break;
          length += value.length;
          if (length > 1024) return reply(503);
          chunks.push(value);
        }
      } finally {
        void reader.cancel().catch(() => {});
      }
      const bytes = new Uint8Array(length);
      let offset = 0;
      for (const chunk of chunks) {
        bytes.set(chunk, offset);
        offset += chunk.length;
      }
      const result = JSON.parse(new TextDecoder().decode(bytes));
      if (result.status === 201 && result.receipt === report.id) {
        return reply(201, { accepted: true, receipt: report.id });
      }
      if ([400, 409, 429, 503].includes(result.status)) {
        return reply(result.status);
      }
    } catch {
      /* Never log a payload, credential or upstream database error. */
    }
    return reply(503);
  };
}
