/** One small sound: a tone from one height to another in hertz, or noise above a height. The times are in seconds. */
type Blip = { wave: 'square' | 'triangle' | 'sine' | 'noise'; from: number; to?: number; at?: number; long: number; loud: number };
/** Short notes, one after another. */
const run = (wave: 'square' | 'triangle' | 'sine', each: number, loud: number, ...heights: number[]): Blip[] =>
	heights.map((from, i) => ({ wave, from, at: i * each, long: i === heights.length - 1 ? each * 4 : each * 1.2, loud }));

export const EFFECTS = {
	hover: [{ wave: 'square', from: 700, long: 0.025, loud: 0.018 }],
	press: [{ wave: 'square', from: 520, to: 840, long: 0.06, loud: 0.05 }],
	open: run('triangle', 0.05, 0.09, 392, 587, 784),
	close: run('triangle', 0.05, 0.09, 784, 587, 392),

	grass: [{ wave: 'noise', from: 3400, long: 0.05, loud: 0.035 }],
	road: [{ wave: 'noise', from: 1500, long: 0.035, loud: 0.035 }],
	stone: [{ wave: 'noise', from: 1000, long: 0.03, loud: 0.03 }, { wave: 'triangle', from: 190, to: 110, long: 0.05, loud: 0.07 }],
	splash: [{ wave: 'noise', from: 900, long: 0.17, loud: 0.04 }, { wave: 'sine', from: 320, to: 620, at: 0.03, long: 0.08, loud: 0.03 }],

	rustle: [0, 0.12, 0.21].map((at) => ({ wave: 'noise', from: 2400, at, long: 0.08, loud: 0.08 })),
	door: [{ wave: 'triangle', from: 260, to: 70, long: 0.4, loud: 0.14 }, { wave: 'noise', from: 500, long: 0.3, loud: 0.03 }],
	light: run('sine', 0.08, 0.08, 880, 1320, 1760),
	rise: [{ wave: 'triangle', from: 45, to: 95, long: 2.6, loud: 0.3 }],
	legend: [{ wave: 'triangle', from: 130, to: 36, long: 1.1, loud: 0.4 }, { wave: 'noise', from: 600, long: 0.8, loud: 0.12 }],
	sparkle: run('sine', 0.06, 0.07, 1568, 1976, 2349, 3136),

	/** The horn of the boat two times, and waves along its side. A trip takes 4 seconds. */
	boat: [
		...[0.1, 0.75].flatMap((at) => [110, 165].map((from) => ({ wave: 'square' as const, from, to: from * 0.96, at, long: at < 0.5 ? 0.7 : 1.6, loud: 0.07 }))),
		...[0.3, 1.2, 2.1, 3].map((at) => ({ wave: 'noise' as const, from: 700, at, long: 0.9, loud: 0.05 }))
	],
	/** Two notes in the cabin, and an engine that goes faster and faster. */
	plane: [
		{ wave: 'sine', from: 659, at: 0.05, long: 0.6, loud: 0.09 },
		{ wave: 'sine', from: 523, at: 0.35, long: 0.9, loud: 0.09 },
		...Array.from({ length: 30 }, (_, i) => ({ wave: 'triangle' as const, from: 70 + i * 3, at: 0.2 + i * 0.12, long: 0.2, loud: 0.13 })),
		{ wave: 'noise', from: 1200, at: 0.5, long: 3.3, loud: 0.05 }
	],

	throw: [{ wave: 'square', from: 280, to: 950, long: 0.3, loud: 0.05 }, { wave: 'noise', from: 1800, long: 0.25, loud: 0.03 }],
	shut: [{ wave: 'square', from: 1200, to: 240, long: 0.12, loud: 0.07 }],
	wobble: [{ wave: 'triangle', from: 240, to: 170, long: 0.08, loud: 0.2 }, { wave: 'noise', from: 2600, at: 0.02, long: 0.03, loud: 0.05 }],
	free: [{ wave: 'square', from: 260, to: 1100, long: 0.16, loud: 0.07 }, { wave: 'noise', from: 900, long: 0.18, loud: 0.07 }],
	/** Quick small feet, and then it is gone. */
	fled: [...[0, 1, 2, 3, 4, 5].map((i) => ({ wave: 'noise' as const, from: 1600 + i * 500, at: i * 0.07, long: 0.04, loud: 0.12 - i * 0.016 })), { wave: 'square', from: 880, to: 150, at: 0.1, long: 0.55, loud: 0.07 }],
	caught: run('square', 0.11, 0.08, 587, 587, 784, 988, 1175),

	hit: [{ wave: 'noise', from: 500, long: 0.12, loud: 0.13 }, { wave: 'square', from: 210, to: 70, long: 0.12, loud: 0.09 }],
	hard: [{ wave: 'noise', from: 300, long: 0.24, loud: 0.2 }, { wave: 'square', from: 260, to: 45, long: 0.24, loud: 0.13 }],
	miss: [{ wave: 'noise', from: 3600, long: 0.16, loud: 0.05 }],
	heal: run('sine', 0.09, 0.1, 523, 659, 784, 1047),
	slow: [{ wave: 'square', from: 420, to: 190, long: 0.35, loud: 0.06 }],
	faint: [{ wave: 'square', from: 520, to: 70, long: 0.5, loud: 0.08 }],
	won: run('square', 0.12, 0.08, 523, 659, 784, 1047, 784, 1047),
	lost: run('triangle', 0.2, 0.14, 440, 392, 349, 262)
} satisfies Record<string, Blip[]>;
export type Effect = keyof typeof EFFECTS;

/** What one step sounds like. The kind of the ground is more important than the place around it. */
export const stepOn = (kind: string, place: string): Effect =>
	kind === 'shallow' || kind === 'deep' ? 'splash' : place === 'Cave' || place === 'Mountain' ? 'stone' : kind === 'road' || place === 'Town' || place === 'Shore' ? 'road' : 'grass';

export function sound(ctx: BaseAudioContext, out: AudioNode, blips: Blip[], higher = 1) {
	for (const { wave, from, to = from, at = 0, long, loud } of blips) {
		const start = ctx.currentTime + at;
		const gain = new GainNode(ctx, { gain: 0 });
		gain.gain.setValueAtTime(0, start);
		gain.gain.linearRampToValueAtTime(loud, start + 0.005);
		gain.gain.exponentialRampToValueAtTime(0.0008, start + long);
		gain.connect(out);
		let source: AudioScheduledSourceNode;
		if (wave === 'noise') {
			const buffer = ctx.createBuffer(1, Math.ceil(long * ctx.sampleRate), ctx.sampleRate);
			buffer.getChannelData(0).forEach((_, i, all) => (all[i] = Math.random() * 2 - 1));
			source = new AudioBufferSourceNode(ctx, { buffer });
			source.connect(new BiquadFilterNode(ctx, { type: 'highpass', frequency: from * higher })).connect(gain);
		} else {
			const tone = new OscillatorNode(ctx, { type: wave, frequency: from * higher });
			tone.frequency.setValueAtTime(from * higher, start);
			tone.frequency.exponentialRampToValueAtTime(to * higher, start + long);
			tone.connect(gain);
			source = tone;
		}
		source.start(start);
		source.stop(start + long + 0.01);
	}
}
