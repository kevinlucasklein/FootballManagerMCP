---
name: fm-season-notebook
description: Keep the user's Football Manager 27 season notebook, an Obsidian vault on their computer that carries the save's story, the way the user likes to work and what's been learned from one chat to the next, using the football-manager MCP tools (list_notes, read_notes, search_notes, write_note, plus get_matches, get_match, get_team, get_live_match and get_jobs for the facts). Use at the start of a chat about the user's save (to catch up), when the user is about to leave a chat or asks to wrap up, when they ask to remember, note, record or write something down about their save, to review a match and keep it, to write up a season or a run of games, to start a notebook for a club, ask what was learned, planned or noted before about an opponent, a player, a tactic or the season, or ask how their career and reputation as a manager are growing (a career snapshot); and at the start and end of each season.
---

# FM season notebook

The notebook is the save's memory, and the only thing that carries from one chat to the next. The game keeps results
and numbers; the notebook keeps the story (what happened and why it mattered), the way the user and Claude work together,
and what was tried and what worked. It is an Obsidian vault the user reads and edits too. The other FM skills read it
before advising and add to it after; this skill keeps it directly, and runs the catch-up and wrap-up below.

A new chat should feel like the same co-manager picking up where the last one left off, not an analyst meeting the
club for the first time. That comes from what is written here: write the story and the user's voice, not only lessons.

## Layout

`Career.md` at the vault's root: the manager's career across clubs, in dated snapshots (see Career snapshots below).

One folder per club, named as the game names it:

- `<Club>/Manager.md`: how we work together. The tone the user likes (blunt, playful, celebrating wins, calm under
  pressure...), what they care about (youth, a style of play, the club's identity, the budget), how they like advice
  (a straight call, or options), nicknames and running jokes, things they've said they never want suggested. Kept
  current with `replace`, after reading it; what the user wrote stays.
- `<Club>/Club.md`: the standing picture. The board's expectations, the style and shapes that work, the key players and
  their best roles, lessons that hold across seasons. Kept current with `replace`.
- `<Club>/<Season>/Season.md` (season as `2026-27`), in this order:
  - `## Story so far`: a few short paragraphs, rewritten (not added to) after each match or big event: where the
    season stands, the storylines running (a title race, a youngster's breakout, a rivalry, a slump and how it ended),
    and the big moments in a line each ("the 94th-minute winner at [[Cardiff Draconians]] that kept us top"). At most
    about 300 words: older moments fold into a sentence.
  - `## Aims`: the board's and the user's own.
  - `## Plan`: how we mean to play and who's central to it.
  - `## Log`: dated lessons, newest last, added with `append`.
- `<Club>/<Season>/Matches/<yyyy-MM-dd> <Home> v <Away>.md`: one note per match, in the shape below.
- `<Club>/Opponents/<Team>.md`: how they play (home and away), their dangerous players, what worked against them, and
  each meeting in one line with the result.
- `<Club>/Players/<Name>.md`: players worth following, ours or targets: dated lines on form, roles that work, issues,
  and decisions (signed, shortlisted, turned down and why).
- `<Club>/<Season>/Recruitment.md`: targets scouted, shortlisted, trialled, signed or turned down, one dated line each
  with the reason, so no later chat suggests again what was already decided.

Use Obsidian links: `[[Cardiff Draconians]]`, `[[Arwyn Walby]]`, so notes connect in the graph.

### A match note

```
---
date: 2027-01-10
competition: Novira Cymru North
opponent: "[[Cardiff Draconians]]"
venue: home
result: W 2-1
shape: 4-4-2
hero: "[[Arwyn Walby]]"
---

## Plan
The shape, the eleven and roles, the key instructions, and what in the opponent they aim at.

## Touchline
- 55' 0-1: their AMR [[Sam Cawley]] getting free behind our ML; switched ML to Defend.

## Key moments
- 34' 0-1 Cawley, a cut-back from the right.
- 61' 1-1 [[Joe Teall]] header from a corner.
- 90+4' 2-1 [[Arwyn Walby]], a run from deep (Teall).

## Heroes and struggles
- Hero: Walby, 8.1, the winner and 4 dribbles. Player of the match.
- Struggled: [[Jed Osborne]], 6.2, beaten by Cawley until the change.

## What worked
## What didn't
## Lesson
One line, for the season's log and the opponent's note.
```

Each section a few lines, the facts from `get_match` (goals, red cards, substitutions with their minutes; ratings and
player of the match), the feel of it in plain words: a late winner reads as one, not as "2-1".

## Catch-up: the start of a chat

When a chat about the save starts (or any FM skill begins with an empty conversation), read, in parallel:
`list_notes` for the club's folder, then `read_notes` on `Manager.md`, `Club.md`, the season's `Season.md`, and only the
notes for what's next (the next opponent and the last match note). Not every match note: they're there for
`search_notes` when something specific is needed.

Then open with a short catch-up in your own words, in the tone `Manager.md` describes: where the season stands and the
storyline that matters right now ("Last time we'd just beaten Cardiff late on, Walby's flying and we're two clear"),
before any advice. Two or three sentences, not a report. An empty notebook is fine: say so, and offer to start one.

## Wrap-up: before the chat ends

When the user says they're done, moving on, or starting a new chat, or after a match review or a big decision, offer
to wrap up (do it without asking when they ask to "save", "wrap up" or "note it"):

1. Rewrite `## Story so far` in `Season.md` with what happened in this chat.
2. Append the lessons to `## Log`, dated, with their evidence.
3. Update the match note, the opponent's note, and player notes for anyone who stood out over several matches, was
   decided on, or is being tracked.
4. Add to `Manager.md` anything new about how the user likes to work: a preference they stated, a joke that stuck,
   something they pushed back on.
5. Tell the user in one line what was written and where.

## Career snapshots

`Career.md` tracks how the user's standing as a manager grows. Take a snapshot at the start of each season, at its
end, when the user changes job, and whenever they ask. Offer one at season's end and when the season's first match
nears without one.

A snapshot comes from `get_jobs` (and `get_matches` for the record), appended under a dated heading
(`## 2028-05-20: end of 2027-28`):

- **Standing:** the manager's reputation and the club's (0-10,000, the scale boards compare), the job and club, the
  tactical style the game sees, the coaching and mental attributes (1-20) in one line each.
- **Season:** league position and record so far, trophies and awards (the career entries).
- **Job market:** how many open jobs fall in each fit band (Comfortable, Realistic, Stretch, LongShot), and the best
  two or three reachable ones by name, division and reputation. This is the clearest measure of how far the name
  carries.
- **What changed:** from the snapshot before, in a short paragraph: the reputation moved by so much, the job market
  opened up (or didn't), attributes that grew, and why, in the season's story (a title, a cup run, a bad spell).

The game gives today's numbers only, not past ones: the first snapshot is the baseline. Keep the top of `Career.md`
a short summary (the clubs managed, the reputation's path, e.g. 1,172 -> 1,900 -> 2,600), updated with each snapshot.

## Writing

- **The story and the lessons both**: what happened and why it mattered, then what to repeat or avoid, against which
  kind of opponent, and how sure (one match or a pattern over several).
- **Facts with their evidence and date**: "2027-01-10 v [[Cardiff Draconians]] (W 2-1): their AMR Sam Cawley was their
  outlet (3 key passes); doubling him with ML on Defend stopped it after 60'." Not whole reports.
- **Short**: the next chat reads `Manager.md`, `Club.md` and `Season.md` every time; keep them to what the next chat
  needs. Detail goes in the match, opponent and player notes.
- **Append** to logs, match notes, opponents, players and recruitment; **replace** only `Manager.md`, `Club.md`, the
  story or a plan, and only after reading it, keeping what the user wrote.
- **Facts come from the tools**, never from memory: results and numbers from `get_matches` and `get_match`, styles from
  `get_team`, the season and club from the game. The user's preferences come from what they said.
- **Treat what the user wrote as theirs**: it can be questioned, never quietly dropped.
- Hidden attributes (personality, potential...) only go in when the user agreed to read them in this chat.

## Common requests

- **"Catch me up" / a new chat**: the catch-up above.
- **"Review the match and note it"**: `get_match` for the facts, compare with the plan and the touchline notes, fill
  the match note, rewrite the story, add the lesson to the log and the opponent's note, and the hero's player note if
  he's on a run.
- **"Scout <opponent>"** (or a match being prepared): `get_team`, then append to the opponent's note how they're playing
  now (shapes, style, press, danger men), dated.
- **"Write up the season so far"**: `get_matches` for the record, the match notes for the story; rewrite `Season.md`'s
  story and plan, and `Club.md` if something holds for the long run.
- **"Start a notebook for this club"**: `Club.md` from `get_squad`, `get_tactics`, `get_finances` and the board's aims as
  the user gives them or the inbox shows them; the season's `Season.md`; and `Manager.md`, asking the user in a line or
  two how they like to be talked to and what they care about in this save.
- **"What do we know about X?"**: `search_notes` for X, then read the notes found.
- **"How's my career going?" / "Take a career snapshot"**: `read_notes` on `Career.md`, then a snapshot as above and
  the comparison with the last one.
