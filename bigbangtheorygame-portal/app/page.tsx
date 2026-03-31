'use client';

import { useEffect, useState } from 'react';
import { Choice, ChoiceStat, PlayResult, ScoreEntry } from '@/app/models/game';
import { getChoices, getChoiceStats, play, getScoreboard, resetScoreboard } from '@/app/services/gameService';
import PentagonChoices from '@/app/components/PentagonChoices';
import RoundResult from '@/app/components/RoundResult';
import Scoreboard from '@/app/components/Scoreboard';
import StatsPanel from '@/app/components/StatsPanel';
import PlayerNameForm from '@/app/components/PlayerNameForm';

interface SessionScore {
    wins: number;
    losses: number;
    ties: number;
}

export default function HomePage() {
    const [playerName, setPlayerName] = useState<string | null>(null);
    const [choices, setChoices] = useState<Choice[]>([]);
    const [scoreboard, setScoreboard] = useState<ScoreEntry[]>([]);
    const [stats, setStats] = useState<ChoiceStat[]>([]);
    const [lastResult, setLastResult] = useState<PlayResult | null>(null);
    const [session, setSession] = useState<SessionScore>({ wins: 0, losses: 0, ties: 0 });
    const [playing, setPlaying] = useState(false);
    const [error, setError] = useState<string | null>(null);

    useEffect(() => {
        if (playerName === null) return;

        getChoices()
            .then(setChoices)
            .catch(() => setError('Could not reach the game API. Make sure it is running.'));

        getScoreboard(playerName)
            .then(setScoreboard)
            .catch(() => {});

        getChoiceStats()
            .then(setStats)
            .catch(() => {});
    }, [playerName]);

    function handleNameSubmit(name: string) {
        setPlayerName(name);
        setSession({ wins: 0, losses: 0, ties: 0 });
        setLastResult(null);
        setError(null);
    }

    async function handleChoice(choiceId: number) {
        setPlaying(true);
        setError(null);
        try {
            const result = await play(choiceId, playerName ?? undefined);
            setLastResult(result);
            setSession(prev => ({
                wins:   prev.wins   + (result.results === 'win'  ? 1 : 0),
                losses: prev.losses + (result.results === 'lose' ? 1 : 0),
                ties:   prev.ties   + (result.results === 'tie'  ? 1 : 0),
            }));
            const [updated, updatedStats] = await Promise.all([
                getScoreboard(playerName ?? undefined),
                getChoiceStats(),
            ]);
            setScoreboard(updated);
            setStats(updatedStats);
        } catch {
            setError('Something went wrong. Please try again.');
        } finally {
            setPlaying(false);
        }
    }

    async function handleReset() {
        try {
            await resetScoreboard();
        } catch {
            setError('Could not reset the scoreboard.');
            return;
        }
        // Return to name entry so the next player can identify themselves.
        setPlayerName(null);
        setScoreboard([]);
        setLastResult(null);
        setSession({ wins: 0, losses: 0, ties: 0 });
    }

    if (playerName === null) {
        return <PlayerNameForm onSubmit={handleNameSubmit} />;
    }

    return (
        <main className="min-h-screen bg-gray-950 text-white flex flex-col items-center px-4 py-12 gap-10">
            <div className="text-center">
                <h1 className="text-3xl sm:text-4xl font-bold tracking-tight">
                    Rock · Paper · Scissors · Lizard · Spock
                </h1>
                <p className="text-gray-400 mt-2 text-sm">
                    Playing as <span className="text-indigo-400 font-medium">{playerName}</span>
                </p>
            </div>

            <div className="flex gap-8 text-center">
                <div>
                    <p className="text-2xl font-bold text-green-400">{session.wins}</p>
                    <p className="text-xs text-gray-500 uppercase tracking-wider">Wins</p>
                </div>
                <div>
                    <p className="text-2xl font-bold text-red-400">{session.losses}</p>
                    <p className="text-xs text-gray-500 uppercase tracking-wider">Losses</p>
                </div>
                <div>
                    <p className="text-2xl font-bold text-yellow-400">{session.ties}</p>
                    <p className="text-xs text-gray-500 uppercase tracking-wider">Ties</p>
                </div>
            </div>

            {error && (
                <p className="text-red-400 text-sm bg-red-400/10 border border-red-400/20 rounded-lg px-4 py-2">
                    {error}
                </p>
            )}

            <PentagonChoices
                choices={choices}
                disabled={playing}
                onChoice={handleChoice}
            />

            {playing && (
                <p className="text-gray-400 text-sm animate-pulse">CPU is choosing...</p>
            )}

            {lastResult && !playing && (
                <RoundResult result={lastResult} choices={choices} />
            )}

            <div className="w-full max-w-lg border-t border-white/10 pt-8 flex flex-col gap-8">
                <StatsPanel stats={stats} choices={choices} />
                <Scoreboard entries={scoreboard} onReset={handleReset} />
            </div>
        </main>
    );
}
