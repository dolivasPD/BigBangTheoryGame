interface Props {
    id: number;
    name: string;
    disabled: boolean;
    onClick: (id: number) => void;
}

const CHOICE_META: Record<number, { emoji: string; color: string }> = {
    1: { emoji: '🪨', color: 'bg-slate-600 hover:bg-slate-500 border-slate-400' },
    2: { emoji: '📄', color: 'bg-blue-700 hover:bg-blue-600 border-blue-400' },
    3: { emoji: '✂️', color: 'bg-orange-600 hover:bg-orange-500 border-orange-400' },
    4: { emoji: '🦎', color: 'bg-green-700 hover:bg-green-600 border-green-400' },
    5: { emoji: '🖖', color: 'bg-purple-700 hover:bg-purple-600 border-purple-400' },
};

export default function ChoiceButton({ id, name, disabled, onClick }: Props) {
    const meta = CHOICE_META[id];

    return (
        <button
            onClick={() => onClick(id)}
            disabled={disabled}
            className={`
                flex flex-col items-center justify-center gap-2
                w-24 h-24 sm:w-28 sm:h-28
                rounded-2xl border-2 text-white font-semibold
                transition-all duration-150 cursor-pointer
                disabled:opacity-40 disabled:cursor-not-allowed
                ${meta.color}
            `}
        >
            <span className="text-3xl">{meta.emoji}</span>
            <span className="text-xs uppercase tracking-widest">{name}</span>
        </button>
    );
}
