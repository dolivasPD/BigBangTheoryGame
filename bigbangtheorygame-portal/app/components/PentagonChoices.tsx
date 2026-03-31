'use client';

import { Choice } from '@/app/models/game';
import ChoiceButton from './ChoiceButton';

// Pentagon order (clockwise from top): Scissors → Spock → Paper → Rock → Lizard
// This matches the classic RPSLS pentagram diagram from The Big Bang Theory.
const PENTAGON_ORDER = [3, 5, 2, 1, 4];

const SIZE = 340;
const CENTER = SIZE / 2;
const RADIUS = 120;
const BTN = 96; // matches w-24 (6rem)

// Compute the center point of each button slot.
// Angle 0 = top (−π/2 from the positive x-axis), then clockwise.
const slots = PENTAGON_ORDER.map((_, i) => {
    const angle = -Math.PI / 2 + (i * 2 * Math.PI) / 5;
    return {
        cx: Math.round(CENTER + RADIUS * Math.cos(angle)),
        cy: Math.round(CENTER + RADIUS * Math.sin(angle)),
    };
});

// Pentagon outer edges + inner star diagonals — together these are all 10
// "beats" connections of the game (each choice beats exactly 2 others).
const EDGES: [number, number][] = [
    [0, 1], [1, 2], [2, 3], [3, 4], [4, 0], // outer pentagon
    [0, 2], [1, 3], [2, 4], [3, 0], [4, 1], // inner star
];

interface Props {
    choices: Choice[];
    disabled: boolean;
    onChoice: (id: number) => void;
}

export default function PentagonChoices({ choices, disabled, onChoice }: Props) {
    return (
        <div className="relative shrink-0" style={{ width: SIZE, height: SIZE }}>
            {/* SVG background: pentagram lines */}
            <svg
                className="absolute inset-0 pointer-events-none"
                width={SIZE}
                height={SIZE}
                aria-hidden="true"
            >
                {EDGES.map(([a, b], i) => (
                    <line
                        key={i}
                        x1={slots[a].cx}
                        y1={slots[a].cy}
                        x2={slots[b].cx}
                        y2={slots[b].cy}
                        stroke="rgba(255,255,255,0.08)"
                        strokeWidth={1.5}
                        strokeLinecap="round"
                    />
                ))}
            </svg>

            {/* Choice buttons positioned at each vertex */}
            {PENTAGON_ORDER.map((choiceId, i) => {
                const choice = choices.find(c => c.id === choiceId);
                if (!choice) return null;
                return (
                    <div
                        key={choiceId}
                        className="absolute"
                        style={{
                            left: slots[i].cx - BTN / 2,
                            top: slots[i].cy - BTN / 2,
                        }}
                    >
                        <ChoiceButton
                            id={choice.id}
                            name={choice.name}
                            disabled={disabled}
                            onClick={onChoice}
                        />
                    </div>
                );
            })}
        </div>
    );
}
