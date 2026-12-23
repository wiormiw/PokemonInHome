import { type Effect, EFFECTS, sound } from './effects.ts';
import { drumsAt, fadesOf, notesOf, pitch, type Song, SONGS, type Tune } from './song.ts';

const KEPT = 'pokemon-in-home:sound';
export const LOUD = 0.55;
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

	/** `played` is the number of bars since the song came in. */
	return (bar: number, start: number, played: number) => {
		const drums = drumsAt(song, played);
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
		const small = song.arp === 'fast' && !(song.builds && !song.rolls && played < 2) ? 16 : 8;
		for (let i = 0; i < small; i++) {
			const [when, note] = [start + (i * 8 * eighth) / small, chord[[1, 2, 3, 2][i % 4]] + (i % 8 > 3 ? 12 : 0)];
			tone(soft, note, when, (8 * eighth) / small, i % 4 ? 0.022 : 0.032, 0.3);
			if (song.sparkles && i % 4 === 2) tone(soft, note + 24, when, eighth, 0.02, 0.1);
		}

		const [root, fifth] = [chord[0], chord[0] + 7];
		const bass = drums === 3 ? Array.from({ length: 8 }, (_, i) => [i, 1, i % 4 === 3 ? 12 : 0]) : drums ? [[0, 3, 0], [3, 3, 0], [6, 1, 12], [7, 1, fifth - root]] : [[0, 8, 0]];
		for (const [i, long, up] of bass) tone('triangle', root + up, start + i * eighth, long * eighth * 0.9, 0.2, 0.5);

		if (song.builds && !song.rolls && !played) hit(start, 0.9, 0.09, 3000);
		if (song.rolls) for (let i = 0; i < 16; i++) hit(start + (i * eighth) / 2, 0.05, 0.012 + 0.0022 * Math.min(40, played * 16 + i), 1800);
		if (drums) for (let i = 0; i < 8; i++) hit(start + i * eighth, 0.04, i % 2 ? 0.035 : 0.018, 7000);
		if (drums > 1) for (const i of [2, 6]) hit(start + i * eighth, 0.13, 0.07, 1400);
		if (drums > 2) for (const i of [0, 3, 4]) kick(start + i * eighth);
	};
}

/** In percent, so 70 is the level that the songs and sounds are written for. */
export type Volume = { music: number; effects: number; isMuted: boolean };
const USUAL: Volume = { music: 70, effects: 70, isMuted: false };

export function readVolume(): Volume {
	try {
		return { ...USUAL, ...JSON.parse(localStorage.getItem(KEPT) ?? '{}') };
	} catch {
		return USUAL;
	}
}

export function keepVolume(volume: Volume) {
	try {
		localStorage.setItem(KEPT, JSON.stringify(volume));
	} catch {
		// Then it is only for now.
	}
}

class Level {
	node?: GainNode;

	connect(ctx: AudioContext) {
		this.node = new GainNode(ctx, { gain: 0 });
		this.node.connect(ctx.destination);
	}

	/** An ear hears a square as even steps. */
	set = (percent: number) => this.node?.gain.setTargetAtTime((percent / 70) ** 2, this.node.context.currentTime, 0.08);
}

type Deck = { volume: GainNode; bar: number; next: number; played: number; song: Song; write: ReturnType<typeof band>; quietAt?: number; fade: { from: number; to: number; at: number; long: number } };

const smooth = (part: number) => (1 - Math.cos(Math.PI * Math.min(1, Math.max(0, part)))) / 2;
const volumeOf = ({ from, to, at, long }: Deck['fade'], now: number) => from + (to - from) * smooth((now - at) / long);

/** Plays the song of the moment again and again. It writes the next bars a little before their time, so a busy moment of the game does not break it. */
export class Radio {
	private ctx?: AudioContext;
	private readonly music = new Level();
	private readonly effects = new Level();
	private tune?: Tune;
	/** The song that plays, and the ones that still go out. */
	private readonly decks = new Map<Tune, Deck>();
	/** Each song goes on where it stopped, so a short meeting does not start the meadow again. */
	private readonly bars = new Map<Tune, number>();

	constructor(private readonly now: () => Tune) {}

	/** Only after a press of the player, because a browser does not let a page start to play by itself. */
	play(volume: Volume) {
		if (this.ctx) return void this.ctx.resume();
		const ctx = (this.ctx = new AudioContext());
		this.music.connect(ctx);
		this.effects.connect(ctx);
		this.set(volume);
		const timer = setInterval(() => ctx.state === 'running' && this.step(ctx), 60);
		const look = () => void (document.hidden ? ctx.suspend() : ctx.resume());
		document.addEventListener('visibilitychange', look);
		this.stop = () => {
			clearInterval(timer);
			document.removeEventListener('visibilitychange', look);
			void ctx.close();
		};
	}

	/** Without it the old page plays on behind the new one. */
	stop = () => {};

	set({ music, effects, isMuted }: Volume) {
		this.music.set(isMuted ? 0 : music);
		this.effects.set(effects);
	}

	/** A short sound over the music. */
	sound(effect: Effect, higher = 1) {
		if (this.ctx?.state === 'running' && this.effects.node) sound(this.ctx, this.effects.node, EFFECTS[effect], higher);
	}

	private step(ctx: AudioContext) {
		const tune = this.now();
		if (tune !== this.tune) this.change(ctx, tune);
		for (const [name, deck] of this.decks) {
			if (deck.quietAt && ctx.currentTime > deck.quietAt) {
				this.bars.set(name, Math.max(0, deck.bar - Math.ceil((deck.next - ctx.currentTime) / barOf(deck.song))));
				deck.volume.disconnect();
				this.decks.delete(name);
				continue;
			}
			for (; deck.next < Math.min(ctx.currentTime + 1, deck.quietAt ?? Infinity); deck.next += barOf(deck.song)) deck.write(deck.bar++ % deck.song.chords.length, deck.next, deck.played++);
		}
	}

	private change(ctx: AudioContext, tune: Tune) {
		const now = ctx.currentTime;
		const { out, wait, come } = fadesOf(this.tune, tune);
		this.tune = tune;

		// All of them, and not only the last one: many short meetings leave more than one song behind.
		for (const [name, deck] of this.decks) {
			if (name === tune || (deck.quietAt && deck.quietAt <= now + out)) continue;
			deck.quietAt = now + out;
			this.fade(deck, 0, now, out);
		}

		// A song that still goes out turns around. A new start would cut it.
		const here = this.decks.get(tune);
		if (here) {
			here.quietAt = undefined;
			return this.fade(here, LOUD, now, come);
		}
		const song: Song = SONGS[tune];
		const start = now + Math.max(0.05, wait);
		const volume = new GainNode(ctx, { gain: 0 });
		volume.connect(this.music.node!);
		const deck: Deck = { song, volume, write: band(ctx, volume, song), bar: song.builds ? 0 : (this.bars.get(tune) ?? 0), next: start, played: 0, fade: { from: 0, to: 0, at: 0, long: 1 } };
		this.decks.set(tune, deck);
		this.fade(deck, LOUD, start, come);
	}

	private fade(deck: Deck, to: number, at: number, long: number) {
		const from = volumeOf(deck.fade, at);
		deck.fade = { from, to, at, long };
		const { gain } = deck.volume;
		const now = deck.volume.context.currentTime;
		// Small lines and not one curve: Firefox does not let go of a curve that already plays, and then the next song never starts.
		gain.cancelScheduledValues(now);
		gain.setValueAtTime(from, now);
		gain.setValueAtTime(from, at);
		for (let i = 1; i <= 24; i++) gain.linearRampToValueAtTime(from + (to - from) * smooth(i / 24), at + (long * i) / 24);
	}
}
