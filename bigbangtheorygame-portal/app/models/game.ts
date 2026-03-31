export interface Choice {
    id: number;
    name: string;
}

export interface PlayResult {
    results: 'win' | 'lose' | 'tie';
    player: number;
    computer: number;
}

export interface ScoreEntry {
    id: string;
    playerId: string | null;
    playerChoice: number;
    computerChoice: number;
    result: string;
    playedAt: string;
}

export interface ChoiceStat {
    choiceId: number;
    timesChosen: number;
    wins: number;
    losses: number;
    ties: number;
}
