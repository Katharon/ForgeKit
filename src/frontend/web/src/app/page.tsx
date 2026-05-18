import { Button } from "@/shared/ui/button";

export default function HomePage() {
  return (
    <main className="mx-auto flex min-h-screen max-w-5xl flex-col items-start justify-center gap-6 px-6">
      <div className="rounded-2xl border border-slate-200 bg-white p-8 shadow-sm">
        <p className="text-sm font-medium uppercase tracking-wide text-slate-500">
          Clean Architecture Template
        </p>
        <h1 className="mt-3 text-4xl font-semibold tracking-tight text-slate-950">
          Enterprise-ready .NET + Next.js baseline
        </h1>
        <p className="mt-4 max-w-2xl text-base leading-7 text-slate-600">
          Backend, frontend, testing, observability, DevSecOps, GitOps, and Kubernetes-ready
          conventions are prepared.
        </p>
        <div className="mt-6">
          <Button>Ready</Button>
        </div>
      </div>
    </main>
  );
}
