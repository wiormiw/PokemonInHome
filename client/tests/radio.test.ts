import { afterEach, beforeEach, expect, it, vi } from 'vitest';
import { LOUD, Radio } from '#lib/game/radio.ts';
import type { Tune } from '#lib/game/song.ts';

/** A browser without a speaker. It only knows how loud each gain is at a time. */
let now = 0;
const gains: Gain[] = [];
type Event = { at: number; to: number; isRamp?: boolean; curve?: { values: Float32Array; long: number } };
/** As strict as Firefox: a curve that already plays cannot be cancelled, and nothing else fits into its time. */
class Param {
	value = 0;
	events: Event[] = [];
	private add(event: Event) {
		event.at = Math.max(event.at, now);
		if (this.events.some(({ at, curve }) => curve && event.at >= at && event.at < at + curve.long)) throw new Error("Can't add events during a curve event");
		this.events.push(event);
	}
	setValueAtTime(to: number, at: number) { this.add({ at, to }); }
	linearRampToValueAtTime(to: number, at: number) { this.add({ at, to, isRamp: true }); }
	cancelScheduledValues(from: number) { this.events = this.events.filter(({ at }) => at < Math.max(from, now)); }
	setValueCurveAtTime(values: Float32Array, at: number, long: number) { this.add({ at, to: values.at(-1)!, curve: { values, long } }); }
	exponentialRampToValueAtTime() {}
	setTargetAtTime() {}
	get heard() {
		const next = this.events.findIndex(({ at }) => at > now);
		const [before, after] = [this.events.at(next === -1 ? -1 : next - 1), next > 0 ? this.events[next] : undefined];
		if (!before || next === 0) return 0;
		if (before.curve && now < before.at + before.curve.long) return before.curve.values[Math.floor(((now - before.at) / before.curve.long) * before.curve.values.length)]!;
		return after?.isRamp ? before.to + ((after.to - before.to) * (now - before.at)) / (after.at - before.at) : before.to;
	}
}
class Node {
	gain = new Param();
	frequency = new Param();
	isOn = true;
	context = { get currentTime() { return now; } };
	to?: unknown;
	connect = (to: unknown) => (this.to = to);
	disconnect() { this.isOn = false; }
	start() {}
	stop() {}
	setPeriodicWave() {}
}
class Gain extends Node {
	constructor() { super(); gains.push(this); }
}
class Context {
	state = 'running';
	sampleRate = 8000;
	destination = {};
	get currentTime() { return now; }
	createBuffer = (_: number, long: number) => ({ getChannelData: () => new Float32Array(long) });
	createPeriodicWave = () => new PeriodicWave();
}
class PeriodicWave {}

beforeEach(() => {
	vi.useFakeTimers();
	now = 0;
	gains.length = 0;
	vi.stubGlobal('document', { addEventListener() {}, hidden: false });
	for (const [name, value] of Object.entries({ AudioContext: Context, GainNode: Gain, OscillatorNode: Node, AudioBufferSourceNode: Node, DelayNode: Node, BiquadFilterNode: Node, PeriodicWave })) vi.stubGlobal(name, value);
});
afterEach(() => void (vi.useRealTimers(), vi.unstubAllGlobals()));

/** Plays the songs in turn, and gives how many are heard at the end of each, and the hardest drop in loudness. */
function play(...turns: [Tune, number][]) {
	let tune: Tune = turns[0]![0];
	const radio = new Radio(() => tune);
	radio.play({ music: 70, effects: 70, isMuted: false });
	const last = new Map<Gain, number>();
	let hardest = 0;
	const heard = turns.map(([next, seconds]) => {
		tune = next;
		for (let i = 0; i < seconds / 0.06; i++) {
			now += 0.06;
			vi.advanceTimersByTime(60);
			// Only the songs: they go to the music level, which is the first one. The rest are notes.
			for (const one of gains.filter(({ to }) => to === gains[0])) {
				const volume = one.isOn ? one.gain.heard : 0;
				hardest = Math.max(hardest, (last.get(one) ?? 0) - volume);
				last.set(one, volume);
			}
		}
		return [...last.values()].filter((volume) => volume > 0.02).map((volume) => +(volume / LOUD).toFixed(1));
	});
	return { heard, hardest: hardest / LOUD };
}

it('plays only the song of the place soon after a meeting, however often they come', () => {
	const meet: [Tune, number][] = [['hush', 0.9], ['common', 1.2], ['road', 0.8], ['hush', 0.9], ['common', 0.7], ['road', 0.4], ['hush', 0.9], ['rare', 1], ['road', 2.3]];
	const { heard, hardest } = play(['road', 5], ...meet, ['hush', 0.9], ['common', 1.5]);
	expect([heard[0], heard.at(-3), heard.at(-1)]).toEqual([[1], [1], [1]]);
	// Nothing is cut: no song loses more than a quarter of its loudness in 60 milliseconds.
	expect(hardest).toBeLessThan(0.25);
});
