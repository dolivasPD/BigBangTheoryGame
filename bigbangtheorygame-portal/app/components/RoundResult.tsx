import { PlayResult, Choice } from '@/app/models/game';

interface Props {
    result: PlayResult;
    choices: Choice[];
}

const OUTCOME_STYLE: Record<string, { label: string; className: string }> = {
    win:  { label: 'You Win!',  className: 'text-green-400' },
    lose: { label: 'You Lose!', className: 'text-red-400' },
    tie:  { label: "It's a Tie!", className: 'text-yellow-400' },
};

const CHOICE_EMOJI: Record<number, string> = {
    1: '🪨', 2: '📄', 3: '✂️', 4: '🦎', 5: '🖖',
};

export default function RoundResult({ result, choices }: Props) {
    const playerChoice = choices.find(c => c.id === result.player);
    const computerChoice = choices.find(c => c.id === result.computer);
    const outcome = OUTCOME_STYLE[result.results];

    return (
        <div className="flex flex-col items-center gap-3 p-6 rounded-2xl bg-white/5 border border-white/10 w-full max-w-sm">
            <span className={`text-2xl font-bold ${outcome.className}`}>
                {outcome.label}
            </span>
            <div className="flex items-center gap-6 text-center">
                <div className="flex flex-col items-center gap-1">
                    <span className="text-4xl">{CHOICE_EMOJI[result.player]}</span>
                    <span className="text-xs text-gray-400 uppercase tracking-wider">You</span>
                    <span className="text-sm text-white">{playerChoice?.name}</span>
                </div>
                <span className="text-gray-500 font-bold text-lg">VS</span>
                <div className="flex flex-col items-center gap-1">
                    <span className="text-4xl">{CHOICE_EMOJI[result.computer]}</span>
                    <span className="text-xs text-gray-400 uppercase tracking-wider">CPU</span>
                    <span className="text-sm text-white">{computerChoice?.name}</span>
                </div>
            </div>
        </div>
    );
}
