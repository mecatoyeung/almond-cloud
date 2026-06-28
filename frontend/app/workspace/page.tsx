import Link from "next/link";

const navigationNodes = [
  {
    name: "Documents",
    children: ["Invoices", "Purchase Orders", "Receipts"],
  },
  {
    name: "Automation",
    children: ["Extraction Rules", "Validation Rules", "Approval Flows"],
  },
  {
    name: "Reports",
    children: ["Daily Summary", "Exception Queue", "Audit Trail"],
  },
];

export default function WorkspacePage() {
  return (
    <div className="almond-surface flex min-h-screen flex-col">
      <header className="mx-auto flex w-full max-w-7xl items-center justify-between px-6 py-5 md:px-10">
        <div className="flex items-center gap-3">
          <div className="font-display text-2xl tracking-tight text-[var(--almond-title)]">Almond</div>
          <span className="rounded-full bg-[var(--almond-soft)] px-3 py-1 text-xs font-semibold uppercase tracking-[0.1em] text-[var(--almond-accent-deep)]">
            Workspace
          </span>
        </div>

        <button
          type="button"
          className="rounded-full border border-[var(--almond-border)] bg-white/80 px-5 py-2 text-sm font-semibold text-[var(--almond-title)] transition hover:border-[var(--almond-accent)] hover:bg-white"
        >
          Account Logout
        </button>
      </header>

      <main className="mx-auto flex w-full max-w-7xl flex-1 flex-col px-6 pb-6 md:px-10 md:pb-8">
        <div className="grid flex-1 gap-6 rounded-3xl border border-[var(--almond-border)] bg-white/80 p-4 shadow-xl backdrop-blur md:grid-cols-[280px_1fr] md:p-6">
          <aside className="rounded-2xl border border-[var(--almond-border)] bg-[var(--almond-soft)] p-4 md:p-5">
            <h2 className="text-sm font-bold uppercase tracking-[0.1em] text-[var(--almond-accent-deep)]">
              Tree Navigation
            </h2>
            <nav className="mt-4 space-y-4">
              {navigationNodes.map((node) => (
                <div key={node.name} className="rounded-xl border border-[var(--almond-border)] bg-white/70 p-3">
                  <p className="text-sm font-semibold text-[var(--almond-title)]">{node.name}</p>
                  <ul className="mt-2 space-y-1 text-sm text-[var(--almond-copy)]">
                    {node.children.map((child) => (
                      <li key={child} className="flex items-center gap-2">
                        <span className="inline-block h-1.5 w-1.5 rounded-full bg-[var(--almond-accent)]" />
                        {child}
                      </li>
                    ))}
                  </ul>
                </div>
              ))}
            </nav>
          </aside>

          <section className="rounded-2xl border border-[var(--almond-border)] bg-white p-5 md:p-7">
            <h1 className="font-display text-3xl text-[var(--almond-title)]">Testing Content Area</h1>
            <p className="mt-3 max-w-3xl leading-8 text-[var(--almond-copy)]">
              This panel is prepared for development testing. You can place live workspace widgets here, such as processing queues, document previews, extraction confidence charts, or approval workflow simulations.
            </p>

            <div className="mt-6 grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
              <article className="rounded-2xl bg-[var(--almond-soft)] p-4">
                <h3 className="font-semibold text-[var(--almond-title)]">Queue Status</h3>
                <p className="mt-2 text-sm text-[var(--almond-copy)]">27 items waiting for review.</p>
              </article>
              <article className="rounded-2xl bg-[var(--almond-soft)] p-4">
                <h3 className="font-semibold text-[var(--almond-title)]">Extraction Accuracy</h3>
                <p className="mt-2 text-sm text-[var(--almond-copy)]">Current confidence average: 98.1%.</p>
              </article>
              <article className="rounded-2xl bg-[var(--almond-soft)] p-4">
                <h3 className="font-semibold text-[var(--almond-title)]">Approval SLA</h3>
                <p className="mt-2 text-sm text-[var(--almond-copy)]">Median processing time: 16 minutes.</p>
              </article>
            </div>

            <div className="mt-8">
              <Link
                href="/"
                className="inline-flex rounded-full border border-[var(--almond-border)] px-5 py-2 text-sm font-semibold text-[var(--almond-title)] transition hover:bg-[var(--almond-cream)]"
              >
                Return to Home
              </Link>
            </div>
          </section>
        </div>
      </main>

      <footer className="px-6 py-5 text-center text-sm text-[var(--almond-copy)] md:px-10">
        All rights reserved by Cato Yeung @ 2026
      </footer>
    </div>
  );
}
