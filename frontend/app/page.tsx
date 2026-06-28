import Link from "next/link";

export default function Home() {
  return (
    <div className="almond-surface flex flex-1 flex-col">
      <header className="mx-auto flex w-full max-w-6xl items-center justify-between px-6 py-6 md:px-10">
        <div className="font-display text-2xl tracking-tight text-[var(--almond-title)]">Almond</div>
        <a
          href="#contact"
          className="rounded-full border border-[var(--almond-accent)] px-5 py-2 text-sm font-semibold text-[var(--almond-title)] transition hover:bg-[var(--almond-accent)] hover:text-white"
        >
          Talk to sales
        </a>
      </header>

      <main className="mx-auto flex w-full max-w-6xl flex-1 flex-col gap-14 px-6 pb-16 pt-4 md:px-10 md:pb-24 md:pt-8">
        <section className="animate-rise grid items-center gap-10 lg:grid-cols-[1.2fr_0.8fr]">
          <div className="space-y-7">
            <p className="inline-block rounded-full bg-white/70 px-4 py-2 text-xs font-semibold uppercase tracking-[0.15em] text-[var(--almond-accent-deep)] shadow-sm ring-1 ring-black/5">
              Document Automation Cloud
            </p>
            <h1 className="font-display text-4xl leading-tight text-[var(--almond-title)] sm:text-5xl md:text-6xl">
              Invoice processing with less paper, fewer repeats, and faster approvals.
            </h1>
            <p className="max-w-2xl text-lg leading-8 text-[var(--almond-copy)]">
              Almond automates document intake, extraction, validation, and routing so your team can stop retyping the same details and focus on decisions that move your business forward.
            </p>
            <div className="flex flex-col gap-4 sm:flex-row">
              <Link
                href="/signin"
                className="inline-flex items-center justify-center rounded-full bg-[var(--almond-accent-deep)] px-7 py-3 text-sm font-semibold text-white transition hover:-translate-y-0.5 hover:shadow-xl"
              >
                Start with Almond
              </Link>
              <a
                href="#security"
                className="inline-flex items-center justify-center rounded-full border border-[var(--almond-border)] bg-white/70 px-7 py-3 text-sm font-semibold text-[var(--almond-title)] transition hover:bg-white"
              >
                See security strengths
              </a>
            </div>
          </div>

          <aside className="animate-rise-delayed rounded-3xl border border-[var(--almond-border)] bg-white/80 p-6 shadow-xl backdrop-blur">
            <p className="text-sm font-semibold uppercase tracking-[0.14em] text-[var(--almond-accent-deep)]">Why teams switch</p>
            <ul className="mt-5 space-y-4 text-[var(--almond-copy)]">
              <li className="rounded-2xl bg-[var(--almond-soft)] p-4">
                <strong className="block text-[var(--almond-title)]">Reduce duplicate effort</strong>
                Capture once, use everywhere across approvals, accounting, and audits.
              </li>
              <li className="rounded-2xl bg-[var(--almond-soft)] p-4">
                <strong className="block text-[var(--almond-title)]">Cut paper dependency</strong>
                Replace physical handovers with searchable, cloud-based workflows.
              </li>
              <li className="rounded-2xl bg-[var(--almond-soft)] p-4">
                <strong className="block text-[var(--almond-title)]">Deploy fast for SMEs</strong>
                Lightweight setup, role-based controls, and predictable monthly costs.
              </li>
            </ul>
          </aside>
        </section>

        <section id="security" className="animate-rise rounded-3xl border border-[var(--almond-border)] bg-white/85 p-8 shadow-xl md:p-10">
          <div className="grid gap-8 md:grid-cols-2">
            <div>
              <h2 className="font-display text-3xl text-[var(--almond-title)]">Highly secure by design</h2>
              <p className="mt-4 leading-8 text-[var(--almond-copy)]">
                Almond is built for organizations that need strong protection without enterprise complexity. Every workflow is protected with layered controls so small and medium businesses can operate with confidence.
              </p>
            </div>
            <ul className="grid gap-4 text-sm text-[var(--almond-copy)] sm:grid-cols-2">
              <li className="rounded-2xl bg-[var(--almond-soft)] p-4">
                <strong className="block text-base text-[var(--almond-title)]">Encrypted end-to-end</strong>
                Data is protected in transit and at rest.
              </li>
              <li className="rounded-2xl bg-[var(--almond-soft)] p-4">
                <strong className="block text-base text-[var(--almond-title)]">Granular access policy</strong>
                Teams only see documents they are authorized to process.
              </li>
              <li className="rounded-2xl bg-[var(--almond-soft)] p-4">
                <strong className="block text-base text-[var(--almond-title)]">Audit-ready logs</strong>
                Full activity history for every invoice action and exception.
              </li>
              <li className="rounded-2xl bg-[var(--almond-soft)] p-4">
                <strong className="block text-base text-[var(--almond-title)]">Resilient cloud operations</strong>
                Secure backups and dependable uptime for daily processing.
              </li>
            </ul>
          </div>
        </section>

        <section id="contact" className="animate-rise-delayed rounded-3xl bg-[var(--almond-accent-deep)] p-8 text-white shadow-xl md:p-10">
          <h2 className="font-display text-3xl">Built for every SME team that handles invoices</h2>
          <p className="mt-4 max-w-3xl leading-8 text-white/90">
            Finance, operations, and admin teams can automate repetitive document handling while keeping strict control over sensitive records. Almond gives you security, speed, and simplicity in one cloud platform.
          </p>
          <div className="mt-7 flex flex-wrap gap-4">
            <a
              href="#"
              className="rounded-full bg-white px-6 py-3 text-sm font-semibold text-[var(--almond-accent-deep)] transition hover:bg-[var(--almond-cream)]"
            >
              Request demo
            </a>
            <a
              href="#"
              className="rounded-full border border-white/50 px-6 py-3 text-sm font-semibold text-white transition hover:border-white"
            >
              Download brochure
            </a>
          </div>
        </section>
      </main>
    </div>
  );
}
