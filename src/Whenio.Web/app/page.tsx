import { Suspense } from 'react';
import { DailyChallengeGame } from '@/components/DailyChallengeGame';
import { DailyChallengeLoader } from '@/components/DailyChallengeLoader';

export default function HomePage() {
  return (
    <div className="flex min-h-screen flex-col">
      <header className="border-b border-zinc-800 bg-zinc-900/50 px-4">
        <div className="mx-auto flex max-w-5xl items-center justify-between py-4">
          <h1 className="text-lg font-bold tracking-[0.25em]">WHENIO</h1>
        </div>
      </header>

      <main className="mx-auto flex w-full max-w-3xl flex-1 flex-col justify-center p-4 px-2 sm:px-12">
        <Suspense fallback={<Loading />}>
          <DailyChallengeLoader />
        </Suspense>
      </main>
    </div>
  );
}

function Loading() {
  return (
    <div className="flex w-full animate-pulse flex-col rounded-2xl border border-zinc-800 bg-zinc-900/50 p-4">
      <div className="aspect-video w-full rounded-xl bg-zinc-950"></div>
      <div className="mt-16 h-4 w-full bg-zinc-950"></div>
      <div className="mt-16 flex justify-between border-b border-zinc-800 pb-6">
        <div className="h-16 w-24 rounded-lg bg-zinc-950"></div>
        <div className="h-16 w-36 rounded-lg bg-zinc-950"></div>
      </div>
      <div className="h-8"></div>
    </div>
  );
}
