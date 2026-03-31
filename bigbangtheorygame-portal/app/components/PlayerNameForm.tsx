'use client';

import { useState } from 'react';

interface Props {
    onSubmit: (name: string) => void;
}

export default function PlayerNameForm({ onSubmit }: Props) {
    const [name, setName] = useState('');

    function handleSubmit(e: React.FormEvent) {
        e.preventDefault();
        const trimmed = name.trim();
        if (trimmed) onSubmit(trimmed);
    }

    return (
        <div className="flex flex-col items-center justify-center min-h-screen bg-gray-950 px-4">
            <div className="flex flex-col items-center gap-8 w-full max-w-sm">
                <div className="text-center">
                    <h1 className="text-3xl font-bold text-white tracking-tight">
                        Rock · Paper · Scissors · Lizard · Spock
                    </h1>
                    <p className="text-gray-500 mt-2 text-sm">As seen on The Big Bang Theory</p>
                </div>

                <form onSubmit={handleSubmit} className="flex flex-col gap-4 w-full">
                    <label className="text-gray-300 text-sm font-medium" htmlFor="playerName">
                        Enter your name to start
                    </label>
                    <input
                        id="playerName"
                        type="text"
                        value={name}
                        onChange={e => setName(e.target.value)}
                        placeholder="Your name"
                        maxLength={30}
                        autoFocus
                        className="
                            w-full px-4 py-3 rounded-xl
                            bg-white/5 border border-white/10 text-white
                            placeholder-gray-600
                            focus:outline-none focus:border-white/30
                            transition-colors
                        "
                    />
                    <button
                        type="submit"
                        disabled={!name.trim()}
                        className="
                            w-full py-3 rounded-xl font-semibold text-white
                            bg-indigo-600 hover:bg-indigo-500
                            disabled:opacity-40 disabled:cursor-not-allowed
                            transition-colors cursor-pointer
                        "
                    >
                        Let&apos;s Play
                    </button>
                </form>
            </div>
        </div>
    );
}
