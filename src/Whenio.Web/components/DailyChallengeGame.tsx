'use client';

import React from 'react';
import { components } from '@/lib/api/schema';
import Image from 'next/image';
import { ErrorCard } from '@/components/ErrorCard';
import { apiClient } from '@/lib/api/client';
import Error from 'next/error';

type ChallengeResponse = components['schemas']['ChallengeResponse'];

interface DailyChallengeGameProps {
  challenge: ChallengeResponse;
}

const PLAYER_ID_KEY = 'playerId';

function getPlayerId() {
  const id = window.localStorage.getItem(PLAYER_ID_KEY);
  if (id) return id;

  const createdId = crypto.randomUUID();
  window.localStorage.setItem(PLAYER_ID_KEY, createdId);
  return createdId;
}

export function DailyChallengeGame({ challenge }: DailyChallengeGameProps) {
  const seconds = 271;

  const [guessSeconds, updateGuess] = React.useState(90);
  const [submitting, setSubmitting] = React.useState(false);
  const [error, setError] = React.useState(false);
  const [score, setScore] = React.useState<number | null>(null);

  async function handleSubmit(e: React.SubmitEvent<HTMLFormElement>) {
    e.preventDefault();
    if (submitting) return;
    setSubmitting(true);

    const playerId = getPlayerId();
    const score = Math.floor(Math.random() * 100);

    try {
      const data = await apiClient.POST('/matches', { body: { playerId, score } });
      console.log(data);
      setSubmitting(false);
    } catch {
      setError(true);
    }

    setScore(score);
  }

  if (error) return <ErrorCard />;

  return (
    <div className="flex w-full flex-col rounded-2xl border border-zinc-800 bg-zinc-900/50 p-4">
      <div className="relative aspect-video w-full rounded-xl bg-zinc-950">
        <Image
          src={challenge.frameUrl}
          alt={`Frame from ${challenge.title}`}
          fill
          unoptimized
          preload
          fetchPriority="high"
          className="object-contain"
        />
      </div>
      <form onSubmit={handleSubmit}>
        <div className="relative mt-16 flex h-4 w-full items-center bg-zinc-950">
          <TrailMarks seconds={seconds} className="absolute h-full w-full" />
          <input
            type="range"
            className="timeline-slider z-10 -ml-2.25 h-full w-[calc(100%+1.25rem-2px)] shrink-0"
            value={guessSeconds}
            onChange={(e) => updateGuess(Number(e.target.value))}
            min={0}
            max={seconds}
            step={1}
          />
        </div>
        <div className="mt-16 flex justify-between border-b border-zinc-800 pb-6">
          <div className="flex items-end gap-4">
            <div className="font flex h-16 w-24 items-center justify-center rounded-lg border-2 border-zinc-600">
              <h2 className="font-mono text-xl font-semibold tracking-[0.25em]">
                {getTimestamp(guessSeconds)}
              </h2>
            </div>
            <span
              className="text-center font-semibold text-emerald-400"
              style={{ visibility: score ? 'visible' : 'hidden' }}
            >
              {score} / 100
            </span>
          </div>
          <button
            type="submit"
            className="flex h-16 w-36 cursor-pointer items-center justify-center rounded-lg bg-sky-700 text-[1.5rem] font-bold tracking-wider text-zinc-950 hover:bg-sky-800 hover:text-zinc-400 active:text-zinc-900"
          >
            GUESS ▶
          </button>
        </div>
        <div className="h-8"></div>
      </form>
    </div>
  );
}

interface TrailMarksProps extends React.ComponentPropsWithoutRef<'div'> {
  seconds: number;
}

const TrailMarks = React.memo(function TrailMarks({ seconds, className }: TrailMarksProps) {
  let fullSeconds = Math.floor(seconds / 10) * 10;
  let relativeWidth = (fullSeconds / seconds) * 100;
  let lastFullVisible = fullSeconds - Math.floor(seconds / 60) * 60 >= 30;
  let lastSecondVisible = seconds - fullSeconds >= 5;
  let marks = Math.floor(seconds / 10) + 1;

  let lastMinuteIndex = Math.floor(seconds / 60) * 6 - Number(!lastFullVisible);
  let lastSecondIndex = Math.floor(seconds / 10) - Number(!lastSecondVisible);

  let innerLabelsVisible = seconds <= 840;
  let secondLastLabelVisible = seconds <= 600 && innerLabelsVisible;

  return (
    <div className={className} style={{ pointerEvents: 'none' }}>
      <div className="flex h-full w-full">
        <div
          className="flex h-full shrink-0 items-center justify-between"
          style={{ width: `${relativeWidth.toFixed(2)}%` }}
        >
          {Array.from({ length: marks }).map((_, index) => {
            if (index <= lastMinuteIndex && index % 6 === 0) {
              return (
                <span key={index} className="relative h-full w-0.5 bg-zinc-500">
                  <label
                    className="absolute top-4 left-1/2 text-[0.5rem] opacity-50 sm:text-xs"
                    style={{
                      transform: index !== 0 ? 'translateX(-50%)' : '',
                      visibility:
                        (innerLabelsVisible && index !== lastMinuteIndex) ||
                        index === 0 ||
                        (secondLastLabelVisible && index === lastMinuteIndex)
                          ? 'visible'
                          : 'hidden',
                    }}
                  >
                    {Math.floor(index / 6)}:00
                  </label>
                </span>
              );
            }

            if (index <= lastSecondIndex) {
              return <span key={index} className="h-1/2 w-0.5 bg-zinc-500/50"></span>;
            }

            return <span key={index} className="invisible h-1/2 w-0.5 bg-zinc-500/50"></span>;
          })}
        </div>
        <span className="absolute top-0 right-0 h-full w-0.5 bg-zinc-500">
          <label className="absolute top-4 right-1/2 text-[0.5rem] opacity-50 sm:text-xs">
            {getTimestamp(seconds)}
          </label>
        </span>
      </div>
    </div>
  );
});

function getTimestamp(second: number) {
  let minutes = Math.floor(second / 60);
  let seconds = second - minutes * 60;

  return `${minutes}:${seconds.toString().padStart(2, '0')}`;
}

function getSecondsFromTimestamp(timestamp: string) {
  const [minutes, seconds] = timestamp.split(':').map(Number);

  return minutes * 60 + seconds;
}
