import { createHandler } from "../functions/submit-report/handler.ts";

function assert(value: unknown, message: string): asserts value {
  if (!value) throw new Error(message);
}
const psql = Deno.env.get("WW_TEST_PSQL");
const port = Deno.env.get("WW_TEST_PGPORT");

Deno.test({
  name:
    "real PostgreSQL concurrent duplicate/conflict + actual C# client over local HTTP",
  ignore: !psql || !port,
  fn: async () => {
    const sql = async (query: string) => {
      const child = new Deno.Command(psql!, {
        args: [
          "-X",
          "-q",
          "-A",
          "-t",
          "-h",
          "127.0.0.1",
          "-p",
          port!,
          "-U",
          "postgres",
          "-d",
          "postgres",
          "-v",
          "ON_ERROR_STOP=1",
        ],
        stdin: "piped",
        stdout: "piped",
        stderr: "piped",
      }).spawn();
      const writer = child.stdin.getWriter();
      await writer.write(new TextEncoder().encode(query));
      await writer.close();
      const result = await child.output();
      assert(
        result.success,
        "Local test SQL failed: " + new TextDecoder().decode(result.stderr),
      );
      return new TextDecoder().decode(result.stdout).trim();
    };
    await sql(
      "truncate reporting_private.reports, reporting_private.rate_windows;",
    );
    // Only the PostgREST boundary is adapted locally: the real migration functions and grants run in PostgreSQL.
    const transport: typeof fetch = async (_url, init) => {
      assert(
        new Headers(init?.headers).get("apikey") === "local-test-only",
        "Server credential missing",
      );
      const { p_report } = JSON.parse(init?.body as string);
      const literal = JSON.stringify(p_report).replaceAll("'", "''");
      const result = await sql(
        `set role service_role; select public.ww_submit_report('${literal}'::jsonb);`,
      );
      return new Response(result, {
        headers: { "content-type": "application/json" },
      });
    };
    const handler = createHandler({
      url: "https://local-db.test",
      serviceRoleKey: "local-test-only",
    }, transport);
    const server = Deno.serve(
      { hostname: "127.0.0.1", port: 0, onListen() {} },
      handler,
    );
    const address =
      `http://127.0.0.1:${server.addr.port}/functions/v1/submit-report`;
    try {
      const report = {
        id: crypto.randomUUID(),
        response: "A dragon's inbox.",
        reason: "Other",
        comments: null,
        appVersion: "0.2.0",
        modelVersion: "Qwen2.5-1.5B-Instruct Q4_K_M",
      };
      const submit = (body: unknown) =>
        fetch(address, {
          method: "POST",
          headers: { "content-type": "application/json" },
          body: JSON.stringify(body),
        });
      const replies = await Promise.all(
        Array.from({ length: 8 }, () => submit(report)),
      );
      for (const response of replies) {
        assert(response.status === 201, "Concurrent duplicate failed");
        assert((await response.json()).receipt === report.id, "Wrong receipt");
      }
      assert(
        await sql("select count(*) from reporting_private.reports;") === "1",
        "Duplicate row persisted",
      );
      const conflict = await submit({ ...report, comments: "changed" });
      assert(conflict.status === 409, "Conflicting retry accepted");
      await conflict.body?.cancel();
      assert(
        await sql(
          "select sum(attempts) from reporting_private.rate_windows;",
        ) ===
          "9",
        "Counter not shared across transactions",
      );
      assert(
        await sql(
          "select payload->>'response' from reporting_private.reports;",
        ) === report.response,
        "Original content changed",
      );
      const client = await new Deno.Command("dotnet", {
        args: [
          "run",
          "--project",
          "supabase/tests/client-contract",
          "-c",
          "Release",
          "--no-restore",
          "--",
          address,
        ],
        stdout: "piped",
        stderr: "piped",
      }).output();
      assert(
        client.success,
        new TextDecoder().decode(client.stdout) +
          new TextDecoder().decode(client.stderr),
      );
      console.log(new TextDecoder().decode(client.stdout).trim());
      assert(
        await sql("select count(*) from reporting_private.reports;") === "2",
        "C# report not persisted",
      );
      assert(
        await sql(
          "select sum(attempts) from reporting_private.rate_windows;",
        ) ===
          "12",
        "Consent/validation or retry counter mismatch",
      );
      await sql(
        "insert into reporting_private.rate_windows(minute,attempts) values (date_trunc('minute',now()),100),(date_trunc('minute',now())+interval '1 minute',100) on conflict(minute) do update set attempts=100;",
      );
      const limited = await submit(report);
      assert(
        limited.status === 429 && limited.headers.get("retry-after") === "60",
        "Persistent rate limit not exposed over HTTP",
      );
      await limited.body?.cancel();
    } finally {
      await server.shutdown();
    }
  },
});
