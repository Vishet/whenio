import { Suspense } from 'react';
import { DailyChallengeGame } from '@/components/DailyChallengeGame';
import { DailyChallengeLoader } from '@/components/DailyChallengeLoader';

export default function HomePage() {
  return (
    <div className="flex min-h-screen flex-col">
      <header className="border-b border-zinc-800/80 bg-[#0b0d11]/90 backdrop-blur">
        <div className="mx-auto flex w-full max-w-5xl items-center justify-between px-4 py-4 sm:px-6">
          <div className="flex items-center gap-3">
            <h1 className="text-lg font-bold tracking-[0.25em] text-zinc-100">WHENIO</h1>
            <span className="rounded-full border border-amber-500/30 bg-amber-500/10 px-2.5 py-0.5 font-mono text-[11px] font-medium tracking-wider text-amber-400 uppercase">
              Daily Challenge
            </span>
          </div>

          <span className="font-mono text-xs text-zinc-500">Frame Timestamp Game</span>
        </div>
      </header>

      <main className="mx-auto flex w-full max-w-5xl flex-1 flex-col items-center justify-center px-4 py-8 sm:px-6">
        <Suspense fallback={<ChallengeSkeleton />}>
          <DailyChallengeLoader />
        </Suspense>
      </main>
    </div>
  );
}

function ChallengeSkeleton() {
  return (
    <div className="w-full max-w-4xl animate-pulse rounded-2xl border border-zinc-800/90 bg-[#12151c] p-5 sm:p-7">
      <div className="mb-4 flex items-center justify-between">
        <div className="space-y-2">
          <div className="h-3 w-16 rounded bg-zinc-800" />
          <div className="h-5 w-48 rounded bg-zinc-800" />
        </div>
        <div className="h-6 w-24 rounded-full bg-zinc-800" />
      </div>
      <div className="aspect-video w-full rounded-xl bg-zinc-900" />
      <div className="mt-10 h-2 w-full rounded-full bg-zinc-800" />
      <div className="mt-8 flex items-center justify-between">
        <div className="h-11 w-64 rounded-lg bg-zinc-800" />
        <div className="h-11 w-40 rounded-lg bg-zinc-800" />
      </div>
    </div>
  );
}
