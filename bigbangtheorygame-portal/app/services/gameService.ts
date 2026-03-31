import { Choice, ChoiceStat, PlayResult, ScoreEntry } from '@/app/models/game';

const BASE_URL = process.env.NEXT_PUBLIC_API_URL ?? 'http://localhost:5000';

export async function getChoices(): Promise<Choice[]> {
    const res = await fetch(`${BASE_URL}/choices`);
    if (!res.ok) throw new Error('Failed to load choices.');
    return res.json();
}

export async function play(playerChoiceId: number, playerId?: string): Promise<PlayResult> {
    const res = await fetch(`${BASE_URL}/play`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ player: playerChoiceId, playerId }),
    });
    if (!res.ok) throw new Error('Failed to play round.');
    return res.json();
}

export async function getScoreboard(playerId?: string): Promise<ScoreEntry[]> {
    const url = playerId
        ? `${BASE_URL}/scoreboard?playerId=${encodeURIComponent(playerId)}`
        : `${BASE_URL}/scoreboard`;
    const res = await fetch(url, { cache: 'no-store' });
    if (!res.ok) throw new Error('Failed to load scoreboard.');
    return res.json();
}

export async function resetScoreboard(): Promise<void> {
    const res = await fetch(`${BASE_URL}/scoreboard`, { method: 'DELETE' });
    if (!res.ok) throw new Error('Failed to reset scoreboard.');
}

export async function getChoiceStats(): Promise<ChoiceStat[]> {
    const res = await fetch(`${BASE_URL}/scoreboard/stats`, { cache: 'no-store' });
    if (!res.ok) throw new Error('Failed to load choice stats.');
    return res.json();
}
