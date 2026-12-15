import { createHandler } from "../functions/submit-report/handler.ts";

function assert(value: unknown): asserts value {
  if (!value) throw new Error("Health assertion failed");
}
const config = { url: "https://db.test/", serviceRoleKey: "server-test-only" };
const endpoint = "https://reports.test/functions/v1/submit-report/health";

Deno.test("health GET uses server-only read-only RPC and returns only an uncached boolean", async () => {
  let calls = 0;
  const handler = createHandler(config, (url, init) => {
    calls++;
    assert(url === "https://db.test/rest/v1/rpc/ww_reporting_health");
    assert(
      init?.method === "GET" && init.body === undefined &&
        init.redirect === "error",
    );
    assert(init.signal instanceof AbortSignal);
    assert(init.cache === "no-store");
    assert(new Headers(init.headers).get("apikey") === config.serviceRoleKey);
    return Promise.resolve(Response.json(true));
  });
  for (const path of [endpoint, "https://reports.test/submit-report/health"]) {
    const response = await handler(new Request(path));
    assert(response.status === 200 && await response.text() === '{"ok":true}');
    assert(response.headers.get("cache-control") === "no-store");
  }
  const wrongMethod = await handler(
    new Request(endpoint, { method: "POST", body: "{}" }),
  );
  assert(
    wrongMethod.status === 405 && wrongMethod.headers.get("allow") === "GET",
  );
  assert(
    (await handler(new Request("https://reports.test/submit-report")))
      .status === 405,
  );
  assert(calls === 2);
});

Deno.test("health fails closed for missing configuration, DB errors and malformed/oversize results", async () => {
  for (
    const respond of [
      () => Response.json(false),
      () => new Response("true", { status: 201 }),
      () => Response.json({ ok: true }),
      () => new Response("credential/report/database error", { status: 500 }),
      () => new Response("true" + " ".repeat(17)),
      () => new Response("not-json"),
      () => {
        throw new Error("private database details");
      },
    ]
  ) {
    const response = await createHandler(
      config,
      () => Promise.resolve(respond()),
    )(new Request(endpoint));
    assert(response.status === 503 && await response.text() === '{"ok":false}');
    assert(response.headers.get("cache-control") === "no-store");
  }
  let calls = 0;
  const response = await createHandler({ url: "", serviceRoleKey: "" }, () => {
    calls++;
    throw new Error();
  })(new Request(endpoint));
  assert(response.status === 503 && calls === 0);
});

Deno.test("unresponsive health database request aborts within a short deadline", async () => {
  const start = performance.now();
  const handler = createHandler(
    config,
    (_url, init) =>
      new Promise((_resolve, reject) => {
        init!.signal!.addEventListener(
          "abort",
          () => reject(new Error("timeout")),
          { once: true },
        );
      }),
  );
  assert((await handler(new Request(endpoint))).status === 503);
  assert(performance.now() - start < 5000);
});
