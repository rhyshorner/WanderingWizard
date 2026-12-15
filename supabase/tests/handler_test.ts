import {
  createHandler,
  maxBodyBytes,
  validateReport,
} from "../functions/submit-report/handler.ts";

export function sample() {
  return {
    id: crypto.randomUUID(),
    response: "A dragon guards the inbox.",
    reason: "Other",
    comments: null,
    appVersion: "0.2.0",
    modelVersion: "Qwen2.5-1.5B-Instruct Q4_K_M",
  };
}
function assert(value: unknown, message = "Assertion failed"): asserts value {
  if (!value) throw new Error(message);
}
function request(value: unknown) {
  return new Request("https://reports.test/submit-report", {
    method: "POST",
    headers: { "content-type": "application/json" },
    body: JSON.stringify(value),
  });
}

Deno.test("validation matches versions, enum, GUID, unknown fields, UTF16 and .NET whitespace", () => {
  const report = sample();
  assert(validateReport(report));
  assert(validateReport({ ...report, isValid: false }));
  assert(!validateReport({ ...report, response: "", isValid: true }));
  assert(validateReport({ ...report, reason: "other" })?.reason === "Other");
  assert(validateReport({ ...report, reason: 5 })?.reason === "Other");
  for (
    const patch of [
      { id: "00000000-0000-0000-0000-000000000000" },
      { response: "\u0085\u2003" },
      { response: "🐉".repeat(1201) },
      { comments: "🐉".repeat(251) },
      { reason: 6 },
      { reason: null },
      { appVersion: "wrong" },
      { modelVersion: "wrong" },
      { prompt: "private" },
      { history: [] },
      { Response: "duplicate" },
      { response: "null\0byte" },
      { comments: "\ud800" },
    ]
  ) {
    assert(!validateReport({ ...report, ...patch }));
  }
  assert(
    validateReport({
      ...report,
      response: "🐉".repeat(1200),
      comments: "🐉".repeat(250),
    }),
  );
  assert(validateReport({ ...report, response: "\ufeff" }));
});

Deno.test("anonymous request maps persisted RPC receipt to exact Android acknowledgement", async () => {
  const report = sample();
  const handler = createHandler({
    url: "https://db.test",
    serviceRoleKey: "local-test-only",
  }, async (url, init) => {
    assert(url === "https://db.test/rest/v1/rpc/ww_submit_report");
    assert(new Headers(init?.headers).get("apikey") === "local-test-only");
    const payload = JSON.parse(init?.body as string);
    assert(Object.keys(payload).join() === "p_report");
    assert(JSON.stringify(payload.p_report) === JSON.stringify(report));
    return Response.json({ status: 201, receipt: report.id });
  });
  const response = await handler(request(report));
  assert(response.status === 201);
  assert(
    JSON.stringify(await response.json()) ===
      JSON.stringify({ accepted: true, receipt: report.id }),
  );
  assert(response.headers.get("cache-control") === "no-store");
});

Deno.test("malformed, missing, unknown, wrong media and streamed/declared oversize never reach DB", async () => {
  let calls = 0;
  const handler = createHandler({
    url: "https://db.test",
    serviceRoleKey: "local-test-only",
  }, () => {
    calls++;
    throw new Error();
  });
  for (
    const payload of [null, [], {}, { ...sample(), comments: 12 }, {
      ...sample(),
      prompt: "extra",
    }]
  ) {
    assert((await handler(request(payload))).status === 400);
  }
  assert(
    (await handler(
      new Request("https://reports.test", {
        method: "POST",
        body: "{",
        headers: { "content-type": "application/json" },
      }),
    )).status === 400,
  );
  assert(
    (await handler(new Request("https://reports.test", { method: "GET" })))
      .status === 405,
  );
  assert(
    (await handler(
      new Request("https://reports.test", { method: "POST", body: "x" }),
    )).status === 415,
  );
  assert(
    (await handler(
      new Request("https://reports.test", {
        method: "POST",
        body: "{}",
        headers: {
          "content-type": "application/json",
          "content-length": String(maxBodyBytes + 1),
        },
      }),
    )).status === 413,
  );
  const stream = new ReadableStream({
    start(c) {
      c.enqueue(new Uint8Array(maxBodyBytes + 1));
      c.close();
    },
  });
  assert(
    (await handler(
      new Request("https://reports.test", {
        method: "POST",
        body: stream,
        headers: { "content-type": "application/json" },
      }),
    )).status === 413,
  );
  assert(calls === 0);
});

Deno.test("DB failure, invalid/oversize acknowledgement and missing configuration never claim success", async () => {
  const responses = [
    () => Response.json({ status: 201, receipt: crypto.randomUUID() }),
    () => Response.json({ status: 200 }),
    () => new Response("upstream credential details", { status: 500 }),
    () => new Response("x".repeat(1025)),
    () => {
      throw new Error("offline");
    },
  ];
  for (const respond of responses) {
    const handler = createHandler({
      url: "https://db.test",
      serviceRoleKey: "local-test-only",
    }, async () => respond());
    const response = await handler(request(sample()));
    assert(response.status === 503);
    assert(await response.text() === "{}");
  }
  assert(
    (await createHandler({ url: "", serviceRoleKey: "" })(request(sample())))
      .status === 503,
  );
});

Deno.test("conflict, rate, capacity statuses preserved without exposing DB errors", async () => {
  for (const status of [400, 409, 429, 503]) {
    const handler = createHandler({
      url: "https://db.test",
      serviceRoleKey: "local-test-only",
    }, async () => Response.json({ status }));
    const response = await handler(request(sample()));
    assert(response.status === status);
    if (status === 429) assert(response.headers.get("retry-after") === "60");
  }
});
