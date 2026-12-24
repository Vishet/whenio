import { apiClient } from '@/lib/api/client';
import { DailyChallengeGame } from '@/components/DailyChallengeGame';
import { connection } from 'next/server';
import { ErrorCard } from '@/components/ErrorCard';

export async function DailyChallengeLoader() {
  try {
    await connection();

    const data = (
      await apiClient.GET('/challenges/daily', {
        cache: 'no-store',
      })
    ).data!;

    return <DailyChallengeGame challenge={data} />;
  } catch {
    return <ErrorCard />;
  }
}
