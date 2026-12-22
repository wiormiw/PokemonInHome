import { notesOf, pitch, type Song, SONGS, type Tune } from './song.ts';

const KEPT = 'pokemon-in-home:music';
/** A player at the edge of the forest goes in and out, so a song of a place waits this long. In milliseconds. */
const SURE = 2500;
const PLACES: Tune[] = ['road', 'town', 'forest', 'sea'];
const hertz = (note: number) => 440 * 2 ** ((note - 69) / 12);
export const barOf = ({ tempo }: Song) => 240 / tempo;

/** The sound of an old console: a wave that is up for only a part of the time. */
function pulse(ctx: BaseAudioContext, part: number) {
	const parts = Float32Array.from({ length: 24 }, (_, n) => (n ? (2 / (n * Math.PI)) * Math.sin(n * Math.PI * part) : 0));
	return ctx.createPeriodicWave(parts, new Float32Array(24));
}

/** The instruments, on any output, so a test can also play into a file. */
export function band(ctx: BaseAudioContext, out: AudioNode, song: Song) {
	const eighth = barOf(song) / 8;
	const [lead, soft] = [pulse(ctx, 0.25), pulse(ctx, 0.5)];
	const noise = ctx.createBuffer(1, ctx.sampleRate / 5, ctx.sampleRate);
	noise.getChannelData(0).forEach((_, i, all) => (all[i] = Math.random() * 2 - 1));
	const echo = new DelayNode(ctx, { delayTime: eighth * 1.5 });
	const back = new GainNode(ctx, { gain: song.drums ? 0.28 : 0.5 });
	echo.connect(back).connect(echo);
	back.connect(out);

	const loud = (at: number, long: number, top: number, end: number) => {
		const gain = new GainNode(ctx, { gain: 0 });
		gain.gain.setValueAtTime(0, at);
		gain.gain.linearRampToValueAtTime(top, at + 0.008);
		gain.gain.exponentialRampToValueAtTime(top * end, at + long * 0.9);
		gain.gain.linearRampToValueAtTime(0, at + long);
		return gain;
	};
	const tone = (wave: PeriodicWave | 'triangle', note: number, at: number, long: number, top: number, end: number) => {
		const from = new OscillatorNode(ctx, { frequency: hertz(note) });
		if (wave instanceof PeriodicWave) from.setPeriodicWave(wave);
		else from.type = 'triangle';
		const gain = loud(at, long, top, end);
		from.connect(gain).connect(out);
		from.start(at);
		from.stop(at + long + 0.01);
		return { from, gain };
	};
	const hit = (at: number, long: number, top: number, above: number) => {
		const from = new AudioBufferSourceNode(ctx, { buffer: noise });
		from.connect(new BiquadFilterNode(ctx, { type: 'highpass', frequency: above })).connect(loud(at, long, top, 0.05)).connect(out);
		from.start(at);
		from.stop(at + long + 0.01);
	};
	const kick = (at: number) => tone('triangle', 40, at, 0.14, 0.26, 0.05).from.frequency.exponentialRampToValueAtTime(42, at + 0.1);

	return (bar: number, start: number) => {
		let at = start;
		for (const { pitch: note, long } of notesOf(song.lead[bar])) {
			if (note !== undefined) {
				const { from, gain } = tone(lead, note, at, long * eighth * 0.94, 0.11, 0.45);
				gain.connect(echo);
				// A long note begins to swing.
				if (long > 2) {
					const swing = new OscillatorNode(ctx, { frequency: 5.5 });
					swing.connect(new GainNode(ctx, { gain: hertz(note) * 0.006 })).connect(from.frequency);
					swing.start(at + eighth);
					swing.stop(at + long * eighth);
				}
			}
			at += long * eighth;
		}

		const chord = song.chords[bar].split(' ').map(pitch);
		const small = song.arp === 'fast' ? 16 : 8;
		for (let i = 0; i < small; i++) {
			const [when, note] = [start + (i * 8 * eighth) / small, chord[[1, 2, 3, 2][i % 4]] + (i % 8 > 3 ? 12 : 0)];
			tone(soft, note, when, (8 * eighth) / small, i % 4 ? 0.022 : 0.032, 0.3);
			if (song.sparkles && i % 4 === 2) tone(soft, note + 24, when, eighth, 0.02, 0.1);
		}

		const [root, fifth] = [chord[0], chord[0] + 7];
		const bass = song.drums === 3 ? Array.from({ length: 8 }, (_, i) => [i, 1, i % 4 === 3 ? 12 : 0]) : song.drums ? [[0, 3, 0], [3, 3, 0], [6, 1, 12], [7, 1, fifth - root]] : [[0, 8, 0]];
		for (const [i, long, up] of bass) tone('triangle', root + up, start + i * eighth, long * eighth * 0.9, 0.2, 0.5);

		if (song.drums) for (let i = 0; i < 8; i++) hit(start + i * eighth, 0.04, i % 2 ? 0.035 : 0.018, 7000);
		if (song.drums > 1) for (const i of [2, 6]) hit(start + i * eighth, 0.13, 0.07, 1400);
		if (song.drums > 2) for (const i of [0, 3, 4]) kick(start + i * eighth);
	};
}

/** Plays the song of the moment again and again. It writes the next bars a little before their time, so a busy moment of the game does not break it. */
export class Radio {
	private ctx?: AudioContext;
	private tune?: Tune;
	private stop?: () => void;
	/** Each song goes on where it stopped, so a short meeting does not start the meadow again. */
	private readonly bars = new Map<Tune, number>();

	constructor(private readonly now: () => Tune) {}

	get wanted() {
		try {
			return localStorage.getItem(KEPT) !== 'off';
		} catch {
			return true;
		}
	}

	/** Only after a press of the player, because a browser does not let a page start to play by itself. */
	play() {
		if (this.ctx) return void this.ctx.resume();
		const ctx = (this.ctx = new AudioContext());
		let since = 0;
		setInterval(() => {
			const next = this.now();
			if (next === this.tune) since = 0;
			else if (!since) since = performance.now();
			const isWalk = this.tune && PLACES.includes(this.tune) && PLACES.includes(next);
			if (next !== this.tune && (!isWalk || performance.now() - since > SURE)) this.change(ctx, next);
		}, 150);
		document.addEventListener('visibilitychange', () => void (document.hidden || !this.wanted ? ctx.suspend() : ctx.resume()));
	}

	want(isOn: boolean) {
		try {
			localStorage.setItem(KEPT, isOn ? 'on' : 'off');
		} catch {
			// Then it is only for now.
		}
		if (isOn) this.play();
		else void this.ctx?.suspend();
	}

	private change(ctx: AudioContext, tune: Tune) {
		this.stop?.();
		this.tune = tune;
		const song: Song = SONGS[tune];
		const out = new GainNode(ctx, { gain: 0.55 });
		out.connect(ctx.destination);
		const write = band(ctx, out, song);
		let [bar, next] = [this.bars.get(tune) ?? 0, ctx.currentTime + 0.15];
		const ahead = () => {
			for (; next < ctx.currentTime + 1.5; next += barOf(song)) write(bar++ % song.chords.length, next);
		};
		ahead();
		const timer = setInterval(ahead, 400);
		this.stop = () => {
			clearInterval(timer);
			// The bar that was playing.
			this.bars.set(tune, Math.max(0, bar - Math.ceil((next - ctx.currentTime) / barOf(song))) % song.chords.length);
			out.gain.setTargetAtTime(0, ctx.currentTime, 0.12);
			setTimeout(() => out.disconnect(), 2000);
		};
	}
}
