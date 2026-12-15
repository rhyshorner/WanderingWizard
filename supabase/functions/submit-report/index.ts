import { createHandler } from "./handler.ts";

// Platform-provided privileged credentials stay inside the function, never in the app.
Deno.serve(createHandler({
  url: Deno.env.get("SUPABASE_URL") ?? "",
  serviceRoleKey: Deno.env.get("SUPABASE_SERVICE_ROLE_KEY") ?? "",
}));
