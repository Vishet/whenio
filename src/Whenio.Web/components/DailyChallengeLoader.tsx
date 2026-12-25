import { connection } from 'next/server';
import { apiClient } from '@/lib/api/client';
import type { components } from '@/lib/api/schema';
import { DailyChallengeGame } from './DailyChallengeGame';

type ChallengeResponse = components['schemas']['ChallengeResponse'];

type DailyChallengeResult =
  { ok: true; challenge: ChallengeResponse } | { ok: false; title: string; message: string };

async function fetchDailyChallenge(): Promise<DailyChallengeResult> {
  try {
    const { data, error } = await apiClient.GET('/challenges/daily', {
      cache: 'no-store',
    });

    if (error || !data) {
      console.error('Failed to fetch daily challenge:', error);
      return {
        ok: false,
        title: 'No challenge available right now',
        message: "Today's daily challenge isn't ready yet. Please check back soon.",
      };
    }

    return { ok: true, challenge: data };
  } catch (err) {
    console.error('Failed to reach API:', err);
    return {
      ok: false,
      title: "Unable to load today's challenge",
      message: "We're having trouble connecting to the server. Please try again in a moment.",
    };
  }
}

export async function DailyChallengeLoader() {
  await connection();

  const result = await fetchDailyChallenge();

  if (!result.ok) {
    return <ErrorCard title={result.title} message={result.message} />;
  }

  return <DailyChallengeGame challenge={result.challenge} />;
}

function ErrorCard({ title, message }: { title: string; message: string }) {
  return (
    <div className="w-full max-w-4xl rounded-2xl border border-zinc-800 bg-[#12151c] p-10 text-center">
      <p className="font-mono text-xs tracking-widest text-amber-400 uppercase">
        Something went wrong
      </p>
      <h2 className="mt-2 text-lg font-semibold text-zinc-100">{title}</h2>
      <p className="mt-2 text-sm text-zinc-400">{message}</p>
    </div>
  );
}
