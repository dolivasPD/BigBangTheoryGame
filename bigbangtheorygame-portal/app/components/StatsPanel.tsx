import { Choice, ChoiceStat } from '@/app/models/game';

const CHOICE_EMOJI: Record<number, string> = {
    1: '🪨',
    2: '📄',
    3: '✂️',
    4: '🦎',
    5: '🖖',
};

interface Props {
    stats: ChoiceStat[];
    choices: Choice[];
}

export default function StatsPanel({ stats, choices }: Props) {
    if (stats.length === 0) return null;

    return (
        <div className="w-full max-w-lg">
            <h2 className="text-sm font-semibold uppercase tracking-widest text-gray-500 mb-3">
                Choice Stats
            </h2>
            <div className="overflow-hidden rounded-xl border border-white/10">
                <table className="w-full text-sm text-left">
                    <thead>
                        <tr className="bg-white/5 text-gray-400 text-xs uppercase tracking-wider">
                            <th className="px-4 py-2">Choice</th>
                            <th className="px-4 py-2 text-center">Played</th>
                            <th className="px-4 py-2 text-center text-green-400">W</th>
                            <th className="px-4 py-2 text-center text-red-400">L</th>
                            <th className="px-4 py-2 text-center text-yellow-400">T</th>
                            <th className="px-4 py-2 text-center">Win %</th>
                        </tr>
                    </thead>
                    <tbody>
                        {stats.map(s => {
                            const choice = choices.find(c => c.id === s.choiceId);
                            const winPct = s.timesChosen > 0
                                ? Math.round((s.wins / s.timesChosen) * 100)
                                : 0;
                            return (
                                <tr key={s.choiceId} className="border-t border-white/5 hover:bg-white/5 transition-colors">
                                    <td className="px-4 py-2 font-medium">
                                        {CHOICE_EMOJI[s.choiceId]} {choice?.name ?? `#${s.choiceId}`}
                                    </td>
                                    <td className="px-4 py-2 text-center text-gray-300">{s.timesChosen}</td>
                                    <td className="px-4 py-2 text-center text-green-400">{s.wins}</td>
                                    <td className="px-4 py-2 text-center text-red-400">{s.losses}</td>
                                    <td className="px-4 py-2 text-center text-yellow-400">{s.ties}</td>
                                    <td className="px-4 py-2 text-center text-gray-300">{winPct}%</td>
                                </tr>
                            );
                        })}
                    </tbody>
                </table>
            </div>
        </div>
    );
}
