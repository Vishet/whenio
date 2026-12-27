'use client';

import { useState, type FormEvent } from 'react';
import Image from 'next/image';
import { apiClient } from '@/lib/api/client';
import type { components } from '@/lib/api/schema';

type ChallengeResponse = components['schemas']['ChallengeResponse'];

interface DailyChallengeGameProps {
  challenge: ChallengeResponse;
}

interface SubmittedResult {
  matchId: string;
  guessedSeconds: number;
  targetSeconds: number;
  score: number;
}

const PLAYER_ID_STORAGE_KEY = 'whenio_player_id';

function clampSeconds(value: number, maxSeconds: number): number {
  return Math.max(0, Math.min(maxSeconds, Math.round(value)));
}

function formatTime(totalSeconds: number): string {
  const mins = Math.floor(totalSeconds / 60);
  const secs = totalSeconds % 60;
  return `${String(mins).padStart(2, '0')}:${String(secs).padStart(2, '0')}`;
}

function parseTimeInput(raw: string, maxSeconds: number): number | null {
  const cleaned = raw.trim();
  const match = cleaned.match(/^(\d{1,2}):(\d{1,2})$/);
  if (!match) return null;

  const mins = Number(match[1]);
  const secs = Number(match[2]);
  if (Number.isNaN(mins) || Number.isNaN(secs) || secs > 59) return null;

  return clampSeconds(mins * 60 + secs, maxSeconds);
}

function buildTimelineLabels(durationSeconds: number): number[] {
  const steps = Math.min(5, Math.max(1, durationSeconds));
  const labels = Array.from({ length: steps + 1 }, (_, index) =>
    Math.round((durationSeconds * index) / steps),
  );
  return Array.from(new Set(labels));
}

function getOrCreatePlayerId(): string {
  const existing = window.localStorage.getItem(PLAYER_ID_STORAGE_KEY);
  if (existing) return existing;

  const created = crypto.randomUUID();
  window.localStorage.setItem(PLAYER_ID_STORAGE_KEY, created);
  return created;
}

function formatDifference(guessedSeconds: number, targetSeconds: number): string {
  const diff = Math.abs(guessedSeconds - targetSeconds);
  if (diff === 0) return 'Exact match!';
  return `${diff}s off`;
}

const FINE_TUNE_STEPS = [-5, -1, 1, 5] as const;

export function DailyChallengeGame({ challenge }: DailyChallengeGameProps) {
  const durationSeconds = Number(challenge.durationSeconds);
  const initialGuess = Math.floor(durationSeconds / 2);
  const timelineLabels = buildTimelineLabels(durationSeconds);

  const [guessSeconds, setGuessSeconds] = useState<number>(initialGuess);
  const [timeInput, setTimeInput] = useState<string>(formatTime(initialGuess));
  const [isSubmitting, setIsSubmitting] = useState<boolean>(false);
  const [alreadySubmitted, setAlreadySubmitted] = useState<boolean>(false);
  const [errorMessage, setErrorMessage] = useState<string | null>(null);
  const [result, setResult] = useState<SubmittedResult | null>(null);

  const progressPercent = durationSeconds > 0 ? (guessSeconds / durationSeconds) * 100 : 0;

  function updateGuess(nextSeconds: number) {
    const clamped = clampSeconds(nextSeconds, durationSeconds);
    setGuessSeconds(clamped);
    setTimeInput(formatTime(clamped));
  }

  function handleTimeInputBlur() {
    const parsed = parseTimeInput(timeInput, durationSeconds);
    if (parsed !== null) {
      updateGuess(parsed);
    } else {
      setTimeInput(formatTime(guessSeconds));
    }
  }

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    if (isSubmitting || alreadySubmitted) return;

    const parsed = parseTimeInput(timeInput, durationSeconds);
    const finalSeconds = parsed !== null ? parsed : guessSeconds;
    if (parsed !== null) {
      updateGuess(parsed);
    }

    setIsSubmitting(true);
    setErrorMessage(null);

    const playerId = getOrCreatePlayerId();

    try {
      const { data, error, response } = await apiClient.POST('/matches', {
        body: {
          playerId,
          challengeId: challenge.id,
          guessedSecond: finalSeconds,
        },
      });

      if (error || !data) {
        if (response.status === 409) {
          setAlreadySubmitted(true);
          setErrorMessage('You have already submitted your attempt for this challenge.');
        } else {
          setErrorMessage(error?.detail ?? error?.title ?? 'Failed to submit your guess.');
        }
        return;
      }

      setResult({
        matchId: data.id,
        guessedSeconds: Number(data.guessedSecond),
        targetSeconds: Number(data.targetSecond),
        score: Number(data.score),
      });
    } catch {
      setErrorMessage('Network error while sending your guess to the API.');
    } finally {
      setIsSubmitting(false);
    }
  }

  return (
    <section className="w-full max-w-4xl rounded-2xl border border-zinc-800/90 bg-[#12151c] p-5 shadow-2xl shadow-black/50 sm:p-7">
      <div className="mb-4 flex flex-wrap items-center justify-between gap-2">
        <div>
          <p className="font-mono text-[11px] tracking-widest text-zinc-500 uppercase">
            Clip Title
          </p>
          <h2 className="text-base font-medium text-zinc-100 sm:text-lg">{challenge.title}</h2>
        </div>

        <span className="rounded-full border border-zinc-700/80 bg-zinc-900/90 px-3 py-1 font-mono text-[11px] tracking-wider text-zinc-300 uppercase">
          {challenge.daily ? 'Daily Frame' : 'Practice Frame'}
        </span>
      </div>

      <div className="relative aspect-video w-full overflow-hidden rounded-xl border border-zinc-800 bg-black">
        <Image
          src={challenge.frameUrl}
          alt={`Frame from ${challenge.title}`}
          fill
          unoptimized
          priority
          className="object-contain select-none"
        />
      </div>

      {result ? (
        <div className="mt-7 rounded-xl border border-amber-500/25 bg-amber-500/5 p-6">
          <div className="flex flex-col gap-3">
            <div>
              <p className="font-mono text-xs tracking-widest text-amber-400 uppercase">
                Match Registered
              </p>
              <p className="mt-1 text-3xl font-semibold tracking-tight text-zinc-100">
                {result.score}
                <span className="text-base font-normal text-zinc-400"> / 100 pts</span>
              </p>
            </div>

            <div className="flex flex-wrap gap-x-6 gap-y-2 text-sm text-zinc-400">
              <p>
                Your guess:{' '}
                <span className="font-mono text-zinc-200">{formatTime(result.guessedSeconds)}</span>
              </p>
              <p>
                Actual timestamp:{' '}
                <span className="font-mono text-amber-400">
                  {formatTime(result.targetSeconds)}
                </span>
              </p>
              <p className="font-mono text-zinc-300">
                {formatDifference(result.guessedSeconds, result.targetSeconds)}
              </p>
            </div>

            <p className="text-xs text-zinc-500">
              One attempt per challenge. Match ID:{' '}
              <span className="font-mono">{result.matchId}</span>
            </p>
          </div>
        </div>
      ) : (
        <form onSubmit={handleSubmit} className="mt-8">
          <div className="relative pt-7">
            <div
              className="pointer-events-none absolute top-0 -translate-x-1/2 rounded-md border border-zinc-700 bg-zinc-900 px-2 py-0.5 font-mono text-xs font-medium text-amber-400 shadow"
              style={{ left: `${progressPercent}%` }}
            >
              {formatTime(guessSeconds)}
            </div>

            <div className="relative flex h-6 items-center">
              <div className="h-1.5 w-full overflow-hidden rounded-full bg-zinc-800">
                <div className="h-full bg-amber-500/80" style={{ width: `${progressPercent}%` }} />
              </div>

              <input
                type="range"
                aria-label="Guess timestamp in seconds"
                min={0}
                max={durationSeconds}
                step={1}
                value={guessSeconds}
                onChange={(e) => updateGuess(Number(e.target.value))}
                disabled={alreadySubmitted}
                className="timeline-slider absolute inset-0 h-full w-full cursor-pointer disabled:cursor-not-allowed"
              />
            </div>

            <div className="mt-2 flex justify-between font-mono text-[11px] text-zinc-500">
              {timelineLabels.map((sec) => (
                <span key={sec}>{formatTime(sec)}</span>
              ))}
            </div>
          </div>

          <div className="mt-6 flex flex-col gap-4 border-t border-zinc-800/80 pt-6 sm:flex-row sm:items-end sm:justify-between">
            <div>
              <label
                htmlFor="timestamp-input"
                className="block font-mono text-[11px] tracking-widest text-zinc-500 uppercase"
              >
                Your Guess
              </label>

              <div className="mt-2 flex flex-wrap items-center gap-2">
                <input
                  id="timestamp-input"
                  type="text"
                  inputMode="numeric"
                  value={timeInput}
                  onChange={(e) => setTimeInput(e.target.value)}
                  onBlur={handleTimeInputBlur}
                  disabled={alreadySubmitted}
                  placeholder={formatTime(initialGuess)}
                  className="w-24 rounded-lg border border-amber-500/50 bg-[#0b0d11] px-3 py-2 text-center font-mono text-lg font-semibold tracking-wider text-zinc-100 transition outline-none focus:border-amber-400 focus:ring-2 focus:ring-amber-500/20 disabled:opacity-50"
                />

                <div className="flex items-center gap-1.5">
                  {FINE_TUNE_STEPS.map((step) => (
                    <button
                      key={step}
                      type="button"
                      onClick={() => updateGuess(guessSeconds + step)}
                      disabled={alreadySubmitted}
                      className="cursor-pointer rounded-lg border border-zinc-800 bg-[#0b0d11] px-2.5 py-2 font-mono text-xs text-zinc-300 transition hover:border-zinc-600 hover:bg-zinc-900 hover:text-white active:scale-95 disabled:cursor-not-allowed disabled:opacity-50"
                    >
                      {step > 0 ? `+${step}s` : `${step}s`}
                    </button>
                  ))}
                </div>
              </div>
            </div>

            <button
              type="submit"
              disabled={isSubmitting || alreadySubmitted}
              className="cursor-pointer rounded-lg bg-amber-500 px-6 py-3 font-mono text-xs font-bold tracking-widest text-zinc-950 uppercase transition hover:bg-amber-400 active:scale-[0.99] disabled:cursor-not-allowed disabled:opacity-50"
            >
              {isSubmitting ? 'Submitting...' : alreadySubmitted ? 'Submitted' : 'Submit Guess ▶'}
            </button>
          </div>

          {errorMessage && (
            <p className="mt-4 rounded-lg border border-red-500/30 bg-red-500/10 px-3 py-2 text-sm text-red-300">
              {errorMessage}
            </p>
          )}

          <p className="mt-5 text-xs text-zinc-500">
            Scrub the timeline or enter a timestamp (MM:SS) to guess when this frame appears.
          </p>
        </form>
      )}
    </section>
  );
}
