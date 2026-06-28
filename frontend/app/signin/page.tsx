import Link from "next/link";

const apiBaseUrl = process.env.NEXT_PUBLIC_API_BASE_URL ?? "http://localhost:5001";
const frontendSignInCompletedUrl = process.env.NEXT_PUBLIC_FRONTEND_SIGNIN_COMPLETED_URL ?? "http://localhost:3000/workspace";

function buildOauthUrl(provider: string): string {
  const encodedReturnUrl = encodeURIComponent(frontendSignInCompletedUrl);
  return `${apiBaseUrl}/api/oauth/${provider}/start?returnUrl=${encodedReturnUrl}`;
}

const socialProviders = [
  {
    name: "Google",
    label: "Continue with Google",
    icon: "G",
    href: buildOauthUrl("google"),
  },
  {
    name: "Microsoft",
    label: "Continue with Microsoft",
    icon: "M",
    href: buildOauthUrl("microsoft"),
  },
  {
    name: "GitHub",
    label: "Continue with GitHub",
    icon: "GH",
    href: buildOauthUrl("github"),
  },
];

export default function SignInPage() {
  return (
    <div className="almond-surface flex min-h-screen items-center px-6 py-10 md:px-10">
      <main className="mx-auto grid w-full max-w-6xl gap-8 rounded-3xl border border-[var(--almond-border)] bg-white/85 p-6 shadow-2xl backdrop-blur md:grid-cols-2 md:p-10">
        <section className="space-y-6 rounded-2xl bg-[var(--almond-soft)] p-6 md:p-8">
          <p className="inline-block rounded-full bg-white px-4 py-2 text-xs font-semibold uppercase tracking-[0.14em] text-[var(--almond-accent-deep)]">
            Welcome to Almond
          </p>
          <h1 className="font-display text-4xl leading-tight text-[var(--almond-title)]">
            Sign in to your secure document automation workspace
          </h1>
          <p className="leading-8 text-[var(--almond-copy)]">
            Access invoice pipelines, approval queues, and audit-ready records in one place.
          </p>
          <ul className="space-y-3 text-sm text-[var(--almond-copy)]">
            <li>Role-based access for finance, operations, and admin teams</li>
            <li>Protected workflow actions and traceable document history</li>
            <li>Fast cloud access for distributed SME teams</li>
          </ul>
          <Link
            href="/"
            className="inline-flex rounded-full border border-[var(--almond-border)] bg-white px-5 py-2 text-sm font-semibold text-[var(--almond-title)] transition hover:bg-[var(--almond-cream)]"
          >
            Back to home
          </Link>
        </section>

        <section className="rounded-2xl border border-[var(--almond-border)] bg-white p-6 md:p-8">
          <form className="space-y-5">
            <div>
              <label
                htmlFor="username"
                className="mb-2 block text-sm font-semibold text-[var(--almond-title)]"
              >
                Username
              </label>
              <input
                id="username"
                name="username"
                type="text"
                autoComplete="username"
                placeholder="Enter username"
                className="w-full rounded-xl border border-[var(--almond-border)] bg-[var(--almond-soft)] px-4 py-3 text-sm text-[var(--almond-title)] outline-none transition focus:border-[var(--almond-accent)] focus:ring-2 focus:ring-[var(--almond-cream)]"
              />
            </div>

            <div>
              <label
                htmlFor="password"
                className="mb-2 block text-sm font-semibold text-[var(--almond-title)]"
              >
                Password
              </label>
              <input
                id="password"
                name="password"
                type="password"
                autoComplete="current-password"
                placeholder="Enter password"
                className="w-full rounded-xl border border-[var(--almond-border)] bg-[var(--almond-soft)] px-4 py-3 text-sm text-[var(--almond-title)] outline-none transition focus:border-[var(--almond-accent)] focus:ring-2 focus:ring-[var(--almond-cream)]"
              />
            </div>

            <button
              type="submit"
              className="w-full rounded-xl bg-[var(--almond-accent-deep)] px-5 py-3 text-sm font-semibold text-white transition hover:brightness-110"
            >
              Sign in
            </button>
          </form>

          <div className="my-6 flex items-center gap-3">
            <div className="h-px flex-1 bg-[var(--almond-border)]" />
            <span className="text-xs font-semibold uppercase tracking-[0.12em] text-[var(--almond-copy)]">
              or continue with
            </span>
            <div className="h-px flex-1 bg-[var(--almond-border)]" />
          </div>

          <div className="space-y-3">
            {socialProviders.map((provider) => (
              <a
                key={provider.name}
                href={provider.href}
                className="flex w-full items-center gap-3 rounded-xl border border-[var(--almond-border)] bg-white px-4 py-3 text-sm font-semibold text-[var(--almond-title)] transition hover:bg-[var(--almond-soft)]"
              >
                <span className="inline-flex h-8 w-8 items-center justify-center rounded-full bg-[var(--almond-soft)] text-xs font-bold text-[var(--almond-accent-deep)]">
                  {provider.icon}
                </span>
                {provider.label}
              </a>
            ))}
          </div>
        </section>
      </main>
    </div>
  );
}
