// The part of the browser game that the Android app uses too: the music, the sounds and the drawings. `pnpm phone` puts it into the app.
import type { BattleRecord, Card, Friend, Owned, Passport, Pokedex, TrainerRecord } from '#lib/api.ts';
import { CARD, drawCard, drawTrainerCard, printOf, TRAINER_CARD } from '#lib/game/card.ts';
import type { Effect } from '#lib/game/effects.ts';
import { isRare } from '#lib/game/kinds.ts';
import { drawInMemory, stillPen } from '#lib/game/pixels.ts';
import { Radio, type Volume } from '#lib/game/radio.ts';
import { type Tune, tuneOf } from '#lib/game/song.ts';
import { drawFace, FACE, lookOf } from '#lib/game/trainer.ts';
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
	/** Nothing while it is not ready. */
	take(id: number) {
		const picture = drawings.get(id);
		drawings.delete(id);
		return picture;
	}
};
Object.assign(window, { phone });
