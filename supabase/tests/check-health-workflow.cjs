const { readFileSync } = require('node:fs');
const { runInNewContext } = require('node:vm');
const { test } = require('node:test');
const assert = require('node:assert/strict');

const workflow = readFileSync('.github/workflows/reporting-health.yml', 'utf8').replaceAll('\r\n', '\n');
const script = workflow.split('        run: |\n')[1].split('\n').map(line => line.slice(10)).join('\n');
const endpoint = 'https://ioaeedofjucocjetdkmb.supabase.co/functions/v1/submit-report/health';

test('workflow schedule, manual trigger and empty permissions', () => {
  assert.match(workflow, /cron: '23 \*\/8 \* \* \*'/);
  assert.match(workflow, /workflow_dispatch:/);
  assert.match(workflow, /permissions: \{\}/);
  assert.match(workflow, /timeout-minutes: 1/);
  assert.doesNotMatch(workflow, /secrets\.|uses:|continue-on-error/);
});

for (const [name, respond, healthy] of [
  ['healthy', () => Response.json({ ok: true }), true],
  ['unavailable', () => new Response('private upstream details', { status: 503 }), false],
  ['unhealthy', () => Response.json({ ok: false }), false],
  ['wrong type', () => Response.json({ ok: 1 }), false],
  ['unexpected metadata', () => Response.json({ ok: true, database: 'private' }), false],
  ['malformed', () => new Response('<html>private</html>'), false],
  ['oversized', () => new Response('x'.repeat(65)), false],
  ['timeout/network', () => { throw new Error('private connection details'); }, false],
  ['redirect', () => new Response(null, { status: 302 }), false],
]) {
  test(`actual workflow script: ${name}`, async () => {
    const process = { exitCode: 0 };
    const output = [];
    let calls = 0;
    await runInNewContext(script, {
      process, TextDecoder,
      console: { log: value => output.push(value), error: value => output.push(value) },
      AbortSignal: { timeout: ms => { assert.equal(ms, 10000); return new AbortController().signal; } },
      fetch: async (url, options) => {
        calls++;
        assert.equal(url, endpoint);
        assert.equal(options.method, 'GET');
        assert.equal(options.cache, 'no-store');
        assert.equal(options.redirect, 'error');
        assert.equal(options.body, undefined);
        assert.equal(Object.keys(options.headers).join(), 'accept');
        return respond();
      },
    });
    assert.equal(calls, 1);
    assert.equal(process.exitCode, healthy ? 0 : 1);
    assert.deepEqual(output, [healthy ? 'Reporting backend health check passed.' : '::error::Reporting backend health check failed.']);
  });
}
