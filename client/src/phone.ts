// The part of the browser game that the Android app uses too: the music, the sounds and the drawings. `pnpm phone` puts it into the app.
import type { BattleRecord, Card, Friend, Owned, Passport, Pokedex, TrainerLook, TrainerRecord } from '#lib/api.ts';
import { CARD, drawCard, drawTrainerCard, printOf, TRAINER_CARD } from '#lib/game/card.ts';
import type { Effect } from '#lib/game/effects.ts';
import { isRare } from '#lib/game/kinds.ts';
import { timeNow } from '#lib/game/light.ts';
import { calm, drawInMemory, pen, stillPen } from '#lib/game/pixels.ts';
import { Radio, type Volume } from '#lib/game/radio.ts';
import { type Tune, tuneOf } from '#lib/game/song.ts';
import { type Facing, STEPS } from '#lib/game/tailor.ts';
import { drawFace, FACE, lookOf, type Part, randomLook } from '#lib/game/trainer.ts';
import { TRIP, Voyage } from '#lib/game/voyage.ts';
import { drawChoice, drawMirror, MIRROR, ROWS } from '#lib/game/wardrobe.ts';
import { lastTeam, statsOf } from '#lib/record.ts';

type Moment = { place?: string; isInBattle?: boolean; isBumping?: boolean; isOmen?: boolean; isCaught?: boolean; foe?: { captureRate: number; isLegend: boolean; isShiny: boolean } };
type Trainer = { passport: Passport; record: TrainerRecord; battles: BattleRecord; pokedex: Pokedex; friends: Friend[]; newest: { items: Owned[] }; kinds: number };

drawInMemory();
let tune: Tune = 'road';
let radio: Radio | undefined;
const drawings = new Map<number, string>();
let last = 0;

/** The app asks for a drawing, and then comes back for it, because it cannot wait for a promise. */
function draw(paint: () => Promise<HTMLCanvasElement>) {
	const id = ++last;
	paint().then((canvas) => canvas.toDataURL('image/png'), () => 'failed').then((picture) => drawings.set(id, picture));
	return id;
}
/** How long the circle opens and closes. */
const WIPE = 380;
/** The app changes its own screen when the trip covers it, and not while the circle still opens. */
let trip: 'opens' | 'covers' | 'over' = 'over';

/** The way to another region, on the whole screen. A circle opens on it, and closes over whatever the app shows then. */
async function sail(to: string, passport: Pick<Passport, 'trainerId' | 'look'>) {
	// The app makes this page as big as the screen first, and the page hears it a bit later.
	for (let i = 0; innerWidth < 100 && i < 60; i++) await new Promise(requestAnimationFrame);
	const by = Math.random() < 0.5 ? 'boat' : 'plane';
	const canvas = page({ width: Math.ceil(innerWidth / 2), height: Math.ceil(innerHeight / 2) });
	const voyage = new Voyage(pen(canvas), canvas.width, canvas.height, by, lookOf(passport), timeNow());
	const says = document.createElement('p');
	const where = document.createElement('b');
	where.textContent = `To ${to}`;
	says.append(where, 'Tap to skip');
	const screen = document.createElement('div');
	screen.className = 'trip';
	screen.append(canvas, says);
	document.body.append(screen);
	radio?.sound(by);

	const [shut, open] = ['circle(0 at 50% 50%)', 'circle(75% at 50% 50%)'];
	screen.animate({ clipPath: [shut, open] }, { duration: WIPE, easing: 'ease-out' }).finished.then(() => (trip = 'covers'));
	let isOver = false;
	screen.onclick = () => (isOver = true);
	let [start, last] = [0, 0];
	await new Promise<void>((done) =>
		requestAnimationFrame(function frame(now) {
			start ||= last = now;
			voyage.draw((now - start) / 1000, Math.min(0.1, (now - last) / 1000));
			last = now;
			// A tap waits a moment too, so the app has its new screen when the circle closes.
			if (now - start > (isOver ? 1000 : TRIP * 1000 - WIPE)) done();
			else requestAnimationFrame(frame);
		})
	);
	await screen.animate({ clipPath: [open, shut] }, { duration: WIPE, easing: 'ease-in', fill: 'forwards' }).finished;
	screen.remove();
}
const page = (size: { width: number; height: number }) => Object.assign(document.createElement('canvas'), size);

const phone = {
	play(volume: Volume) {
		radio ??= new Radio(() => tune);
		radio.play(volume);
	},
	/** The app is not on the screen any more. */
	stop() {
		radio?.stop();
		radio = undefined;
	},
	set: (volume: Volume) => radio?.set(volume),
	sound: (effect: Effect, higher = 1) => radio?.sound(effect, higher),
	at({ place, isInBattle = false, isBumping = false, isOmen = false, isCaught = false, foe }: Moment) {
		tune = tuneOf({ place, isInCave: place === 'Cave', isInBattle, isBumping, isOmen, isCaught, foe: foe && { ...foe, isRare: isRare(foe.captureRate) } });
	},
	/** The answers of the server come as text: the app does not need to know what is in them. */
	card: (text: string) =>
		draw(async () => {
			const canvas = page(CARD);
			await drawCard(canvas, printOf(JSON.parse(text) as Card));
			return canvas;
		}),
	trainer: (text: string) =>
		draw(async () => {
			const { passport, record, battles, pokedex, friends, newest, kinds } = JSON.parse(text) as Trainer;
			const canvas = page(TRAINER_CARD);
			const team = lastTeam(battles, passport.trainerName);
			const stats = statsOf(record, battles, pokedex.entries.filter((one) => one.caughtAt).length, kinds, friends.filter((one) => one.state === 'Friend').length);
			await drawTrainerCard(canvas, passport, record.since, stats, team.length ? team : newest.items.map((one) => ({ ...one, hasFainted: false })));
			return canvas;
		}),
	/** Bigger than it is, so the phone does not make its pixels soft. */
	face: (text: string) =>
		draw(async () => {
			const canvas = page({ width: FACE, height: FACE });
			drawFace(stillPen(canvas), lookOf(JSON.parse(text) as Pick<Passport, 'trainerId' | 'look'>));
			const big = page({ width: FACE * 6, height: FACE * 6 });
			const c = stillPen(big);
			c.imageSmoothingEnabled = false;
			c.drawImage(canvas, 0, 0, big.width, big.height);
			return big;
		}),
	/** What there is to choose, and what this trainer wears now. */
	wardrobe: (text: string) => ({ look: lookOf(JSON.parse(text) as Pick<Passport, 'trainerId' | 'look'>), rows: ROWS }),
	randomLook,
	/** One round of the legs, side by side. */
	mirror: (text: string) =>
		draw(async () => {
			const { look, facing } = JSON.parse(text) as { look: TrainerLook; facing: Facing };
			const strip = page({ width: MIRROR.w * STEPS.walk, height: MIRROR.h });
			const c = stillPen(strip);
			for (let i = 0; i < STEPS.walk; i++) drawMirror(c, look, facing, i / STEPS.walk, i * MIRROR.w);
			return strip;
		}),
	choice: (text: string) =>
		draw(async () => {
			const { look, part, at } = JSON.parse(text) as { look: TrainerLook; part: Part; at: number };
			const canvas = page({ width: FACE, height: FACE });
			drawChoice(stillPen(canvas), look, part, at);
			return canvas;
		}),
	/** The app asks `stage` until the trip is over. Nobody travels when the phone is set to show no animations. */
	trip(to: string, passport: string) {
		if (calm) return;
		trip = 'opens';
		sail(to, JSON.parse(passport)).finally(() => (trip = 'over'));
	},
	stage: () => trip,
	/** Nothing while it is not ready. */
	take(id: number) {
		const picture = drawings.get(id);
		drawings.delete(id);
		return picture;
	}
};
Object.assign(window, { phone });
