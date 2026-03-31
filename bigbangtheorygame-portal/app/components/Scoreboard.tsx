import { ScoreEntry } from '@/app/models/game';

interface Props {
    entries: ScoreEntry[];
    onReset: () => void;
}

const CHOICE_NAME: Record<number, string> = {
    1: 'Rock', 2: 'Paper', 3: 'Scissors', 4: 'Lizard', 5: 'Spock',
};

const RESULT_STYLE: Record<string, string> = {
    win:  'text-green-400',
    lose: 'text-red-400',
    tie:  'text-yellow-400',
};

export default function Scoreboard({ entries, onReset }: Props) {
    return (
        <div className="w-full max-w-lg">
            <div className="flex items-center justify-between mb-3">
                <h2 className="text-lg font-semibold text-white">Recent Results</h2>
                <button
                    onClick={onReset}
                    className="text-xs text-gray-400 hover:text-red-400 transition-colors cursor-pointer"
                >
                    Reset
                </button>
            </div>

            {entries.length === 0 ? (
                <p className="text-gray-500 text-sm text-center py-6">No games played yet.</p>
            ) : (
                <table className="w-full text-sm">
                    <thead>
                        <tr className="text-gray-500 text-xs uppercase tracking-wider border-b border-white/10">
                            <th className="text-left pb-2">Player</th>
                            <th className="text-left pb-2">You</th>
                            <th className="text-left pb-2">CPU</th>
                            <th className="text-left pb-2">Result</th>
                        </tr>
                    </thead>
                    <tbody>
                        {entries.map(entry => (
                            <tr key={entry.id} className="border-b border-white/5">
                                <td className="py-2 text-gray-400">{entry.playerId ?? '—'}</td>
                                <td className="py-2 text-white">{CHOICE_NAME[entry.playerChoice]}</td>
                                <td className="py-2 text-white">{CHOICE_NAME[entry.computerChoice]}</td>
                                <td className={`py-2 font-medium capitalize ${RESULT_STYLE[entry.result]}`}>
                                    {entry.result}
                                </td>
                            </tr>
                        ))}
                    </tbody>
                </table>
            )}
        </div>
    );
}
